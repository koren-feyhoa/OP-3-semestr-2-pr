using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using Ninject.Modules;
using DataAccessLayer;
using Model;
namespace BusinessLogic
{
    public class EntityRepositoryModule: NinjectModule
    {
        public override void Load()
        {
            Bind<EFContext>().ToSelf().InSingletonScope();
            Bind<IRepository<Student>>().To<EntityStudentRepository>().InSingletonScope();
            Bind<IRepository<Speciality>>().To<EntitySpecialityRepository>().InSingletonScope();
        }
    }
}
