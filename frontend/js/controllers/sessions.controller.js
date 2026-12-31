(function () {
  'use strict';

  angular.module('webosphereApp').controller('SessionsController', ['AuthService', 'ApiService', 'ToastService',
    function (AuthService, ApiService, ToastService) {
      var vm = this;
      vm.sessions = [];
      vm.loading = false;
      vm.error = '';

      vm.load = function () {
        vm.loading = true;
        vm.error = '';
        AuthService.getSessions()
          .then(function (list) { vm.sessions = list || []; })
          .catch(function (err) { vm.error = ApiService.extractError(err); })
          .finally(function () { vm.loading = false; });
      };

      vm.activeCount = function () {
        return (vm.sessions || []).filter(function (s) { return s.isActive; }).length;
      };

      vm.revokeAll = function () {
        if (!window.confirm('Sign out and revoke all active sessions for your account?')) return;
        AuthService.logoutAll().then(function () {
          ToastService.info('All sessions revoked.');
        });
      };

      vm.load();
    }
  ]);
})();
