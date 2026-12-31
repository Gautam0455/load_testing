(function () {
  'use strict';

  angular.module('webosphereApp').controller('IntegrationsController', ['ApiService', 'ToastService',
    function (ApiService, ToastService) {
      var vm = this;
      vm.paymentRef = 'INV-2026-5001';
      vm.paymentResult = null;
      vm.paymentLoading = false;

      vm.orderNumber = 'ORD-2026-1002';
      vm.shippingResult = null;
      vm.shippingLoading = false;

      vm.fxResult = null;
      vm.fxLoading = false;

      vm.logs = [];
      vm.logsStats = { total: 0, active: 0, highlight: 0 };
      vm.logsLoading = false;

      vm.loadLogs = function () {
        vm.logsLoading = true;
        ApiService.integrationLogs({ page: 1, pageSize: 15 })
          .then(function (res) {
            vm.logs = res.items || [];
            vm.logsStats = res.stats || { total: 0, active: 0, highlight: 0 };
          })
          .catch(function (err) { ToastService.error(ApiService.extractError(err)); })
          .finally(function () { vm.logsLoading = false; });
      };

      vm.verifyPayment = function () {
        vm.paymentLoading = true;
        ApiService.verifyPayment(vm.paymentRef)
          .then(function (res) {
            vm.paymentResult = res;
            ToastService.success('Payment gateway check completed.');
            vm.loadLogs();
          })
          .catch(function (err) { ToastService.error(ApiService.extractError(err)); })
          .finally(function () { vm.paymentLoading = false; });
      };

      vm.trackShipment = function () {
        vm.shippingLoading = true;
        ApiService.trackShipment(vm.orderNumber)
          .then(function (res) {
            vm.shippingResult = res;
            ToastService.success('Shipment status retrieved.');
            vm.loadLogs();
          })
          .catch(function (err) { ToastService.error(ApiService.extractError(err)); })
          .finally(function () { vm.shippingLoading = false; });
      };

      vm.fetchRates = function (refresh) {
        vm.fxLoading = true;
        ApiService.exchangeRates(refresh)
          .then(function (res) {
            vm.fxResult = res;
            ToastService.info(res.cacheHit ? 'Loaded FX rates from cache.' : 'Fetched fresh FX rates.');
            vm.loadLogs();
          })
          .catch(function (err) { ToastService.error(ApiService.extractError(err)); })
          .finally(function () { vm.fxLoading = false; });
      };

      vm.prettyJson = function (obj) {
        return obj ? JSON.stringify(obj, null, 2) : '';
      };

      vm.loadLogs();
    }
  ]);
})();
