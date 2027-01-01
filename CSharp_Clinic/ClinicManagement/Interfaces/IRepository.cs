using System.Collections.Generic;

namespace ClinicManagement.Interfaces
{
    // Hop dong chung: repository nao cung phai co 6 ham nay.
    // T la "cho trong" se duoc dien bang kieu that (Khoa, PhongKham...).
    public interface IRepository<T>
    {
        List<T> GetAll();
        T GetById(string id);
        void Add(T item);
        void Update(T item);
        void Delete(string id);
        void SaveAll(List<T> list);
    }
}
