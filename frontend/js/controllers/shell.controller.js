(function () {
  'use strict';

  angular.module('webosphereApp').controller('ShellController', ['$scope', '$location', 'AuthService', 'ToastService',
    function ($scope, $location, AuthService, ToastService) {
      var vm = this;
      vm.collapsed = false;
      vm.mobileOpen = false;
      vm.globalQuery = '';

      vm.navGroups = [
        {
          name: 'Overview',
          items: [
            { path: '/dashboard', label: 'Dashboard' },
            { path: '/search', label: 'Global Search' },
            { path: '/reports', label: 'Reports' }
          ]
        },
        {
          name: 'Organization',
          items: [
            { path: '/users', label: 'Users' },
            { path: '/departments', label: 'Departments' },
            { path: '/employees', label: 'Employees' }
          ]
        },
        {
          name: 'Inventory',
          items: [
            { path: '/categories', label: 'Categories' },
            { path: '/suppliers', label: 'Suppliers' },
            { path: '/products', label: 'Products' }
          ]
        },
        {
          name: 'Sales & CRM',
          items: [
            { path: '/customers', label: 'Customers' },
            { path: '/orders', label: 'Orders' },
            { path: '/invoices', label: 'Invoices' }
          ]
        },
        {
          name: 'Support & Platform',
          items: [
            { path: '/tickets', label: 'Support Tickets' },
            { path: '/files', label: 'Documents & Files' },
            { path: '/integrations', label: 'Integrations' },
            { path: '/sessions', label: 'Active Sessions' }
          ]
        }
      ];

      vm.getUser = function () {
        return AuthService.getUser();
      };

      vm.userInitials = function () {
        var user = AuthService.getUser();
        var name = (user && user.fullName ? user.fullName : 'U').trim();
        return name.split(/\s+/).slice(0, 2).map(function (p) { return p.charAt(0).toUpperCase(); }).join('');
      };

      vm.isActive = function (path) {
        return $location.path() === path;
      };

      vm.go = function (path) {
        vm.mobileOpen = false;
        $location.path(path);
      };

      vm.runGlobalSearch = function () {
        var q = (vm.globalQuery || '').trim();
        if (!q) return;
        vm.mobileOpen = false;
        $location.path('/search').search({ q: q });
      };

      vm.logout = function () {
        AuthService.logout().then(function () {
          ToastService.info('You have been signed out.');
        });
      };

      vm.toasts = ToastService.list;
      vm.dismissToast = ToastService.remove;
    }
  ]);
})();
