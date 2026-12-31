(function () {
  'use strict';

  angular.module('webosphereApp').controller('ReportsController', ['ApiService', 'ToastService',
    function (ApiService, ToastService) {
      var vm = this;
      vm.activeType = 'sales';
      vm.loading = false;
      vm.exporting = false;
      vm.error = '';
      vm.report = null;
      vm.filters = { fromDate: '', toDate: '', status: '', priority: '' };

      vm.tabs = [
        { key: 'sales', label: 'Sales & Orders' },
        { key: 'invoices', label: 'Invoices & Aging' },
        { key: 'inventory', label: 'Inventory Valuation' },
        { key: 'tickets', label: 'Support Tickets SLA' },
        { key: 'employees', label: 'Employees & Payroll' }
      ];

      vm.statusOptionsMap = {
        sales: ['New', 'Processing', 'Shipped', 'Delivered', 'Cancelled'],
        invoices: ['Unpaid', 'Partial', 'Paid', 'Overdue'],
        inventory: ['Active', 'Low Stock', 'Out of Stock', 'Inactive'],
        tickets: ['Open', 'In Progress', 'Resolved', 'Closed'],
        employees: ['Active', 'On Leave', 'Inactive']
      };

      vm.selectTab = function (type) {
        vm.activeType = type;
        vm.filters = { fromDate: '', toDate: '', status: '', priority: '' };
        vm.load();
      };

      vm.load = function () {
        vm.loading = true;
        vm.error = '';
        ApiService.report(vm.activeType, cleanFilters())
          .then(function (res) { vm.report = res; })
          .catch(function (err) { vm.error = ApiService.extractError(err); })
          .finally(function () { vm.loading = false; });
      };

      vm.exportAs = function (format) {
        vm.exporting = true;
        ApiService.exportReport(vm.activeType, format, cleanFilters())
          .then(function () { ToastService.success('Exported ' + vm.activeType + ' report as ' + format.toUpperCase() + '.'); })
          .catch(function (err) { ToastService.error(ApiService.extractError(err)); })
          .finally(function () { vm.exporting = false; });
      };

      vm.summaryKeys = function () {
        return vm.report && vm.report.summary ? Object.keys(vm.report.summary) : [];
      };

      vm.formatLabel = function (key) {
        return key.replace(/([A-Z])/g, ' $1').replace(/^./, function (s) { return s.toUpperCase(); });
      };

      function cleanFilters() {
        var out = {};
        if (vm.activeType === 'sales') {
          if (vm.filters.fromDate) out.fromDate = vm.filters.fromDate;
          if (vm.filters.toDate) out.toDate = vm.filters.toDate;
        }
        if (vm.filters.status) out.status = vm.filters.status;
        if (vm.activeType === 'tickets' && vm.filters.priority) out.priority = vm.filters.priority;
        return out;
      }

      vm.load();
    }
  ]);
})();
