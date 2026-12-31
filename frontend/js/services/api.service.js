(function () {
  'use strict';

  angular.module('webosphereApp').factory('ApiService', ['$http', 'APP_CONFIG',
    function ($http, APP_CONFIG) {
      var api = APP_CONFIG.apiUrl;

      function extractError(err) {
        if (!err) return 'Request failed.';
        if (err.data && err.data.message) return err.data.message;
        if (err.data && err.data.modelState) {
          var keys = Object.keys(err.data.modelState);
          if (keys.length) return err.data.modelState[keys[0]].join(' ');
        }
        if (typeof err.data === 'string' && err.data.length < 300) return err.data;
        if (err.status === 0) return 'Unable to reach Webosphere API at ' + api + '. Confirm backend is running.';
        return 'Server returned HTTP ' + err.status + '.';
      }

      function downloadBlob(url, fallbackName) {
        return $http.get(url, { responseType: 'blob', withCredentials: true }).then(function (res) {
          var disposition = res.headers('Content-Disposition') || '';
          var match = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/.exec(disposition);
          var filename = fallbackName || 'download';
          if (match && match[1]) filename = match[1].replace(/['"]/g, '');

          var blobUrl = window.URL.createObjectURL(res.data);
          var a = document.createElement('a');
          a.href = blobUrl;
          a.download = filename;
          document.body.appendChild(a);
          a.click();
          document.body.removeChild(a);
          window.URL.revokeObjectURL(blobUrl);
        });
      }

      return {
        baseUrl: api,
        extractError: extractError,
        downloadBlob: downloadBlob,

        // Health
        health: function () {
          return $http.get(api + '/health').then(function (r) { return r.data; });
        },

        // Generic CRUD
        list: function (endpoint, params) {
          return $http.get(api + '/' + endpoint, { params: params || {} }).then(function (r) { return r.data; });
        },
        lookup: function (endpoint) {
          return $http.get(api + '/' + endpoint + '/lookup').then(function (r) { return r.data; });
        },
        getById: function (endpoint, id) {
          return $http.get(api + '/' + endpoint + '/' + id).then(function (r) { return r.data; });
        },
        create: function (endpoint, payload) {
          return $http.post(api + '/' + endpoint, payload).then(function (r) { return r.data; });
        },
        update: function (endpoint, id, payload) {
          return $http.put(api + '/' + endpoint + '/' + id, payload).then(function (r) { return r.data; });
        },
        remove: function (endpoint, id) {
          return $http.delete(api + '/' + endpoint + '/' + id).then(function (r) { return r.data; });
        },

        // Dashboard
        dashboardSummary: function () {
          return $http.get(api + '/dashboard/summary').then(function (r) { return r.data; });
        },

        // Search
        search: function (q, module, limit) {
          return $http.get(api + '/search', { params: { q: q, module: module || '', limit: limit || 5 } })
            .then(function (r) { return r.data; });
        },

        // Reports
        report: function (type, params) {
          return $http.get(api + '/reports/' + type, { params: params || {} }).then(function (r) { return r.data; });
        },
        exportReport: function (type, format, params) {
          var qs = Object.keys(params || {}).filter(function (k) { return params[k]; })
            .map(function (k) { return encodeURIComponent(k) + '=' + encodeURIComponent(params[k]); });
          qs.push('format=' + encodeURIComponent(format));
          return downloadBlob(api + '/reports/export/' + type + '?' + qs.join('&'), 'webosphere-' + type + '.' + format);
        },

        // Files
        uploadFile: function (formData) {
          return $http.post(api + '/files/upload', formData, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined },
            withCredentials: true
          }).then(function (r) { return r.data; });
        },
        downloadFile: function (id, originalName) {
          return downloadBlob(api + '/files/' + id + '/download', originalName);
        },

        // Integrations
        verifyPayment: function (reference, amount) {
          return $http.post(api + '/integrations/payment-verify', { reference: reference, amount: amount || null })
            .then(function (r) { return r.data; });
        },
        trackShipment: function (orderNumber) {
          return $http.post(api + '/integrations/shipping-track', { orderNumber: orderNumber })
            .then(function (r) { return r.data; });
        },
        exchangeRates: function (refresh) {
          return $http.get(api + '/integrations/exchange-rates', { params: { refresh: !!refresh } })
            .then(function (r) { return r.data; });
        },
        integrationLogs: function (params) {
          return $http.get(api + '/integrations/logs', { params: params || {} }).then(function (r) { return r.data; });
        }
      };
    }
  ]);
})();
