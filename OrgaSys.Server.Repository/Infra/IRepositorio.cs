using NHibernate;
using NHibernate.Criterion;
using OrgaySys.Server.Core.Entidade.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

public interface IRepositorio<TEntity> where TEntity : IEntidadeBase
{
    ISession Session { get; }

    void Salvar(TEntity entidade);

    void Salvar(IEnumerable<TEntity> entidades);

    void Excluir(TEntity entidade);

    void Excluir(IEnumerable<TEntity> entidades);

    TEntity ObterPorId(object id, bool isProxy = true);

    TEntity ObterPorPropriedades(params KeyValuePair<string, object>[] propriedadesParaFiltrar);

    TEntity ObterPorPropriedades(params Expression<Func<TEntity, bool>>[] expressionsPropriedadesFiltrar);

    TRet ObterValorFiltrandoPorPropriedades<TRet>(string propriedadeRetorno, params KeyValuePair<string, object>[] propriedadesParaFiltrar);

    TRet ObterValorFiltrandoPorPropriedades<TRet>(Expression<Func<TEntity, object>> propriedadeRetorno, params Expression<Func<TEntity, bool>>[] propriedadesParaFiltrar);

    int Contar(params KeyValuePair<string, object>[] propriedadesParaFiltrar);

    int Contar(params Expression<Func<TEntity, bool>>[] propriedadesParaFiltrar);

    IList<TRet> ObterValoresFiltrandoPorPropriedades<TRet>(string propriedadeRetorno, params KeyValuePair<string, object>[] propriedadesParaFiltrar);

    bool IsInicializado(object entidade);

    void Inicializa(object entidade);

    void Refresh(object entidade);

    void RemoverDaSessao(object entidade);
}
#if false // Decompilation log
'159' items in cache
------------------
Resolve: 'mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Found single assembly: 'mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Load from: 'C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.6.2\mscorlib.dll'
------------------
Resolve: 'System.Core, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Found single assembly: 'System.Core, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Load from: 'C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.6.2\System.Core.dll'
------------------
Resolve: 'NHibernate, Version=5.3.0.0, Culture=neutral, PublicKeyToken=aa95f207798dfdb4'
Found single assembly: 'NHibernate, Version=5.3.0.0, Culture=neutral, PublicKeyToken=aa95f207798dfdb4'
Load from: 'C:\Fomenti.Net\packages\NHibernate.5.3.11\lib\net461\NHibernate.dll'
------------------
Resolve: 'FluentNHibernate, Version=3.1.0.0, Culture=neutral, PublicKeyToken=8aa435e3cb308880'
Found single assembly: 'FluentNHibernate, Version=3.1.0.0, Culture=neutral, PublicKeyToken=8aa435e3cb308880'
Load from: 'C:\Fomenti.Net\packages\FluentNHibernate.3.1.0\lib\net461\FluentNHibernate.dll'
------------------
Resolve: 'System.Data, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Found single assembly: 'System.Data, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Load from: 'C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.6.2\System.Data.dll'
#endif
