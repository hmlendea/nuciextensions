using System;
using System.Collections;
using System.Collections.Generic;

namespace NuciExtensions.IntegrationTests.Helpers
{
    /// <summary>
    /// An enumerable that records how many times it has been enumerated and whether its enumerator
    /// has been disposed, so single-pass traversal can be asserted across composed operations.
    /// </summary>
    internal sealed class TrackingEnumerable<T> : IEnumerable<T>
    {
        private readonly IReadOnlyList<T> items;

        internal int EnumerationCount { get; private set; }

        internal int DisposeCount { get; private set; }

        internal TrackingEnumerable(IReadOnlyList<T> items)
        {
            ArgumentNullException.ThrowIfNull(items);

            this.items = items;
        }

        public IEnumerator<T> GetEnumerator()
        {
            EnumerationCount += 1;

            return Enumerate();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private IEnumerator<T> Enumerate()
        {
            try
            {
                foreach (T item in items)
                {
                    yield return item;
                }
            }
            finally
            {
                DisposeCount += 1;
            }
        }
    }
}
