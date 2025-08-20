using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services.MediaMarktService
{
    public class MediaMarktOrchestrator
    {
        private readonly MediaMarktService _svc;
        private const int WaitingMinutes = 5;

        public MediaMarktOrchestrator(MediaMarktService svc) => _svc = svc;

        public void StartPipeline()
        {
            // Step 1
            var j1 = BackgroundJob.Enqueue(() => ProcessOrdersJob());

            // Delay after success
            var d1 = BackgroundJob.ContinueJobWith(
                j1, () => DelayMinutes(WaitingMinutes),
                JobContinuationOptions.OnlyOnSucceededState);

            // Step 2
            var j2 = BackgroundJob.ContinueJobWith(
                d1, () => ProcessOrderResponsesJob(),
                JobContinuationOptions.OnlyOnSucceededState);

            var d2 = BackgroundJob.ContinueJobWith(
                j2, () => DelayMinutes(WaitingMinutes),
                JobContinuationOptions.OnlyOnSucceededState);

            // Step 3
            var j3 = BackgroundJob.ContinueJobWith(
                d2, () => ProcessInvoiceJob(),
                JobContinuationOptions.OnlyOnSucceededState);

            var d3 = BackgroundJob.ContinueJobWith(
                j3, () => DelayMinutes(WaitingMinutes),
                JobContinuationOptions.OnlyOnSucceededState);

            // Step 4
            var j4 = BackgroundJob.ContinueJobWith(
                d3, () => ProcessDesadvJob(),
                JobContinuationOptions.OnlyOnSucceededState);

        }


        ///////////////////////////////////////////////

        [AutomaticRetry(Attempts = 100, DelaysInSeconds = new[] { 300 })] // retry every 5 min "forever"
        public async Task ProcessOrdersJob()
        {
            var result = await _svc.ProcessOrdersAsync();
            if (!result.IsSuccess) throw new InvalidOperationException(result.ErrorMessage ?? "ProcessOrders failed.");
        }

        [AutomaticRetry(Attempts = 100, DelaysInSeconds = new[] { 300 })]
        public async Task ProcessOrderResponsesJob()
        {
            var result = await _svc.ProcessOrderResponsesAsync();
            if (!result.IsSuccess) throw new InvalidOperationException(result.ErrorMessage ?? "ProcessOrderResponses failed.");
        }

        [AutomaticRetry(Attempts = 100, DelaysInSeconds = new[] { 300 })]
        public async Task ProcessInvoiceJob()
        {
            var result = await _svc.ProcessInvoiceAsync();
            if (!result.IsSuccess) throw new InvalidOperationException(result.ErrorMessage ?? "ProcessInvoice failed.");
        }

        [AutomaticRetry(Attempts = 100, DelaysInSeconds = new[] { 300 })]
        public async Task ProcessDesadvJob()
        {
            var result = await _svc.ProcessDisadvAsync();
            if (!result.IsSuccess) throw new InvalidOperationException(result.ErrorMessage ?? "ProcessDesadv failed.");
        }

        // a simple delay job to keep spacing between successful steps
        public async Task DelayMinutes(int minutes) => await Task.Delay(TimeSpan.FromMinutes(minutes));
    }

}
