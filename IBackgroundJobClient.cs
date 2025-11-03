using System;
using System.Linq.Expressions;

namespace Daf.Api.Controllers
{
    // Interface for background job client
    public interface IBackgroundJobClient
    {
        /// <summary>
        /// Enqueue a background job for execution
        /// </summary>
        /// <typeparam name="T">The type of service containing the method</typeparam>
        /// <param name="methodCall">Expression pointing to the method to execute</param>
        void Enqueue<T>(Expression<Action<T>> methodCall);
    }
}
