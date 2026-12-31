(function () {
  'use strict';

  angular.module('webosphereApp').controller('DashboardController', ['ApiService', 'ToastService',
    function (ApiService, ToastService) {
      var vm = this;
      vm.loading = true;
      vm.error = '';
      vm.data = null;

      vm.load = function () {
        vm.loading = true;
        vm.error = '';
        ApiService.dashboardSummary()
          .then(function (res) {
            vm.data = res;
          })
          .catch(function (err) {
            vm.error = ApiService.extractError(err);
            ToastService.error(vm.error);
          })
          .finally(function () {
            vm.loading = false;
          });
      };

      vm.maxValue = function (list, field) {
        if (!list || !list.length) return 1;
        var max = 0;
        list.forEach(function (x) {
          var v = Number(x[field] || 0);
          if (v > max) max = v;
        });
        return max || 1;
      };

      vm.barWidth = function (val, list, field) {
        var pct = Math.round((Number(val || 0) / vm.maxValue(list, field)) * 100);
        return Math.max(4, pct) + '%';
      };

      vm.load();
    }
  ]);
})();
