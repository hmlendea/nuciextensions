using System.ComponentModel.DataAnnotations;

namespace NuciExtensions.IntegrationTests.Helpers
{
    /// <summary>
    /// An enumeration that exercises every display-name resolution path: an explicit display name,
    /// an empty display name that falls back to the member name, and no display attribute at all.
    /// </summary>
    public enum DummyDisplayEnum
    {
        [Display(Name = "Praise the Sun!")]
        ValueWithDisplayName,

        [Display]
        ValueWithEmptyDisplayName,

        ValueWithoutDisplayName,
    }
}
