(function () {
  'use strict';

  angular.module('webosphereApp').controller('SearchController', ['$routeParams', '$location', 'ApiService',
    function ($routeParams, $location, ApiService) {
      var vm = this;
      vm.query = $routeParams.q || '';
      vm.module = $routeParams.module || '';
      vm.loading = false;
      vm.error = '';
      vm.result = null;

      vm.modules = [
        { key: '', label: 'All Modules' },
        { key: 'users', label: 'Users' },
        { key: 'departments', label: 'Departments' },
        { key: 'employees', label: 'Employees' },
        { key: 'categories', label: 'Categories' },
        { key: 'suppliers', label: 'Suppliers' },
        { key: 'products', label: 'Products' },
        { key: 'customers', label: 'Customers' },
        { key: 'orders', label: 'Orders' },
        { key: 'invoices', label: 'Invoices' },
        { key: 'tickets', label: 'Tickets' },
        { key: 'files', label: 'Documents' }
      ];

      vm.execute = function () {
        var q = (vm.query || '').trim();
        vm.error = '';
        if (!q) {
          vm.result = null;
          return;
        }
        $location.search({ q: q, module: vm.module || null });
        vm.loading = true;
        ApiService.search(q, vm.module, 10)
          .then(function (res) { vm.result = res; })
          .catch(function (err) { vm.error = ApiService.extractError(err); })
          .finally(function () { vm.loading = false; });
      };

      vm.openRoute = function (route) {
        $location.path(route).search({});
      };

      if (vm.query) {
        vm.execute();
      }
    }
  ]);
})();
