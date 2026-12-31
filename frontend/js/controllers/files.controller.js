(function () {
  'use strict';

  angular.module('webosphereApp').controller('FilesController', ['ApiService', 'ToastService',
    function (ApiService, ToastService) {
      var vm = this;
      vm.items = [];
      vm.totalCount = 0;
      vm.page = 1;
      vm.pageSize = 10;
      vm.stats = { total: 0, active: 0, highlight: 0 };
      vm.search = '';
      vm.categoryFilter = '';
      vm.loading = false;
      vm.uploading = false;
      vm.error = '';

      vm.categories = ['General', 'Contract', 'Invoice', 'Report', 'Policy', 'Technical'];
      vm.uploadForm = { file: null, category: 'General', entityType: '', entityId: '', description: '' };
      vm.showUploadModal = false;

      vm.load = function () {
        vm.loading = true;
        vm.error = '';
        ApiService.list('files', {
          search: vm.search || undefined,
          status: vm.categoryFilter || undefined,
          page: vm.page,
          pageSize: vm.pageSize
        }).then(function (res) {
          vm.items = res.items || [];
          vm.totalCount = res.totalCount || 0;
          vm.stats = res.stats || { total: 0, active: 0, highlight: 0 };
        }).catch(function (err) {
          vm.error = ApiService.extractError(err);
        }).finally(function () {
          vm.loading = false;
        });
      };

      vm.openUpload = function () {
        vm.uploadForm = { file: null, category: 'General', entityType: '', entityId: '', description: '' };
        vm.error = '';
        vm.showUploadModal = true;
        var input = document.getElementById('fileUploadInput');
        if (input) input.value = '';
      };

      vm.submitUpload = function () {
        if (!vm.uploadForm.file) {
          ToastService.error('Please select a file to upload.');
          return;
        }
        var fd = new FormData();
        fd.append('file', vm.uploadForm.file);
        fd.append('category', vm.uploadForm.category || 'General');
        if (vm.uploadForm.entityType) fd.append('entityType', vm.uploadForm.entityType);
        if (vm.uploadForm.entityId) fd.append('entityId', vm.uploadForm.entityId);
        if (vm.uploadForm.description) fd.append('description', vm.uploadForm.description);

        vm.uploading = true;
        ApiService.uploadFile(fd)
          .then(function () {
            ToastService.success('File uploaded successfully.');
            vm.showUploadModal = false;
            vm.page = 1;
            vm.load();
          })
          .catch(function (err) {
            ToastService.error(ApiService.extractError(err));
          })
          .finally(function () {
            vm.uploading = false;
          });
      };

      vm.download = function (doc) {
        ApiService.downloadFile(doc.id, doc.originalName)
          .catch(function (err) { ToastService.error(ApiService.extractError(err)); });
      };

      vm.remove = function (doc) {
        if (!window.confirm('Delete document "' + doc.originalName + '"?')) return;
        ApiService.remove('files', doc.id)
          .then(function () {
            ToastService.success('Document deleted.');
            vm.load();
          })
          .catch(function (err) { ToastService.error(ApiService.extractError(err)); });
      };

      vm.totalPages = function () {
        return Math.max(1, Math.ceil(vm.totalCount / vm.pageSize));
      };

      vm.load();
    }
  ]);
})();
