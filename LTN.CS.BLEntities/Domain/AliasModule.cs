using MyBatis.DataMapper.Configuration.Module;

namespace LTN.CS.BLEntities.Domain
{
    public class AliasModule : Module
    {
        /// <summary>
        /// Override to add code configuration mapping to the <see cref="MyBatis.DataMapper.Configuration.IConfigurationEngine"/>.
        /// </summary>
        public override void Load()
        {
            RegisterAlias<SimpleSqlSource>();
            RegisterAlias<SqlSourceWithParameter>();
            RegisterAlias<SqlSourceWithInlineParameter>();
            RegisterAlias<NVelocityDynamicEngine>();
            //RegisterAlias<IAccount>();
        }
    }
}
