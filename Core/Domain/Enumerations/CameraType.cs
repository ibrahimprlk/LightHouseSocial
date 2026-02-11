using Domain.Common;

namespace Domain.Enumerations
{
    public sealed class CameraType:EnumerationBase
    {
        public CameraType(int id, string name):base(id,name)
        {
            
        }
        public static readonly CameraType SLR = new CameraType(1,"SLR");
        public static readonly CameraType DSLR = new CameraType(2,"DSLR");
        public static readonly CameraType Mirrorless = new CameraType(3,"Mirrorless");
        public static readonly CameraType Phone = new CameraType(4,"Phone");

        public static IEnumerable<CameraType> List() => [SLR, DSLR, Mirrorless, Phone];

        public static CameraType FromId(int id)
        {
            return List().FirstOrDefault(c=>c.Id==id) ?? throw new ArgumentOutOfRangeException(nameof(id));
        }
        public static CameraType FromName(string name) { 
        return List().FirstOrDefault(c=>c.Name.Equals(name,StringComparison.OrdinalIgnoreCase)) ?? throw new ArgumentException($"Invalid name: {name}");
        }
    }
}
