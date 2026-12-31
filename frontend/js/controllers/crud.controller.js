(function () {
  'use strict';

  angular.module('webosphereApp').controller('CrudController', ['$route', '$timeout', 'MODULE_CONFIGS', 'ApiService', 'ToastService',
    function ($route, $timeout, MODULE_CONFIGS, ApiService, ToastService) {
      var vm = this;
      var moduleKey = $route.current.$$route.moduleKey;
      vm.cfg = MODULE_CONFIGS[moduleKey];

      vm.items = [];
      vm.totalCount = 0;
      vm.page = 1;
      vm.pageSize = 10;
      vm.stats = { total: 0, active: 0, highlight: 0 };
      vm.search = '';
      vm.statusFilter = '';
      vm.loading = false;
      vm.error = '';

      vm.lookups = {};
      vm.modalMode = null; // 'create' | 'edit' | 'view' | 'delete'
      vm.form = {};
      vm.selected = null;
      vm.saving = false;
      vm.modalError = '';

      var searchTimer = null;

      vm.loadLookups = function () {
        (vm.cfg.fields || []).forEach(function (f) {
          if (f.type === 'lookup' && f.lookupEndpoint && !vm.lookups[f.lookupEndpoint]) {
            ApiService.lookup(f.lookupEndpoint).then(function (list) {
              vm.lookups[f.lookupEndpoint] = list;
            });
          }
        });
      };

      vm.load = function () {
        vm.loading = true;
        vm.error = '';
        ApiService.list(vm.cfg.endpoint, {
          search: vm.search || undefined,
          status: vm.statusFilter || undefined,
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

      vm.onSearchChange = function () {
        if (searchTimer) $timeout.cancel(searchTimer);
        searchTimer = $timeout(function () {
          vm.page = 1;
          vm.load();
        }, 300);
      };

      vm.applyFilter = function () {
        vm.page = 1;
        vm.load();
      };

      vm.totalPages = function () {
        return Math.max(1, Math.ceil(vm.totalCount / vm.pageSize));
      };

      vm.prevPage = function () {
        if (vm.page > 1) { vm.page--; vm.load(); }
      };

      vm.nextPage = function () {
        if (vm.page < vm.totalPages()) { vm.page++; vm.load(); }
      };

      vm.openCreate = function () {
        vm.modalError = '';
        vm.selected = null;
        vm.form = {};
        var today = new Date().toISOString().slice(0, 10);
        (vm.cfg.fields || []).forEach(function (f) {
          if (f.defaultValue !== undefined) vm.form[f.key] = f.defaultValue;
          else if (f.type === 'date') vm.form[f.key] = today;
          else vm.form[f.key] = '';
        });
        vm.modalMode = 'create';
      };

      vm.openEdit = function (item) {
        vm.modalError = '';
        vm.selected = item;
        vm.form = angular.copy(item);
        if (vm.form.password === undefined && vm.cfg.endpoint === 'users') {
          vm.form.password = '';
        }
        vm.modalMode = 'edit';
      };

      vm.openView = function (item) {
        vm.selected = item;
        vm.modalMode = 'view';
      };

      vm.openDelete = function (item) {
        vm.modalError = '';
        vm.selected = item;
        vm.modalMode = 'delete';
      };

      vm.closeModal = function () {
        vm.modalMode = null;
        vm.modalError = '';
        vm.saving = false;
      };

      vm.save = function () {
        vm.modalError = '';
        var payload = angular.copy(vm.form);
        // Convert numeric & lookup values cleanly
        (vm.cfg.fields || []).forEach(function (f) {
          if (f.type === 'number' && payload[f.key] !== '' && payload[f.key] !== null) {
            payload[f.key] = Number(payload[f.key]);
          }
          if (f.type === 'lookup') {
            payload[f.key] = payload[f.key] ? Number(payload[f.key]) : null;
          }
          if (f.type === 'password' && vm.modalMode === 'edit' && !payload[f.key]) {
            delete payload[f.key];
          }
        });

        vm.saving = true;
        var req = vm.modalMode === 'create'
          ? ApiService.create(vm.cfg.endpoint, payload)
          : ApiService.update(vm.cfg.endpoint, vm.selected.id, payload);

        req.then(function () {
          ToastService.success(vm.cfg.singular + (vm.modalMode === 'create' ? ' created' : ' updated') + ' successfully.');
          vm.closeModal();
          vm.load();
        }).catch(function (err) {
          vm.modalError = ApiService.extractError(err);
        }).finally(function () {
          vm.saving = false;
        });
      };

      vm.confirmDelete = function () {
        vm.saving = true;
        vm.modalError = '';
        ApiService.remove(vm.cfg.endpoint, vm.selected.id)
          .then(function () {
            ToastService.success(vm.cfg.singular + ' deleted successfully.');
            vm.closeModal();
            vm.load();
          })
          .catch(function (err) {
            vm.modalError = ApiService.extractError(err);
          })
          .finally(function () {
            vm.saving = false;
          });
      };

      vm.displayDetailKeys = function (item) {
        if (!item) return [];
        return Object.keys(item).filter(function (k) { return k !== 'passwordHash'; });
      };

      vm.formatLabel = function (key) {
        return key.replace(/([A-Z])/g, ' $1').replace(/^./, function (s) { return s.toUpperCase(); });
      };

      vm.loadLookups();
      vm.load();
    }
  ]);
})();
