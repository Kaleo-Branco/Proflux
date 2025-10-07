// Serviço utilitário para autorização baseado em dados do localStorage

const getUsuario = () => {
  try {
    const usuario = localStorage.getItem('usuario');
    return usuario ? JSON.parse(usuario) : null;
  } catch {
    return null;
  }
};

const getPermissoes = () => {
  try {
    const permissoes = localStorage.getItem('permissoes');
    return permissoes ? JSON.parse(permissoes) : [];
  } catch {
    return [];
  }
};

/**
 * Retorna a lista de grupos do usuário logado.
 * Cada grupo possui: id, nome, isAdministrador.
 * @return {objectList}
 */
const getUserGroups = () => {
  const usuario = getUsuario();
  return usuario && usuario.grupo ? usuario.grupo : [];
};

/**
 * Retorna o ID do usuário logado ou null se não estiver disponível.
 * @return {int}
 */
const getUserId = () => {
  const usuario = getUsuario();
  return usuario && usuario.id ? usuario.id : null;
}

/**
 * Verifica se o usuário pertence a um grupo pelo id.
 * @param {number} grupoId
 * @returns {boolean}
 */
const isInGroup = (grupoId) => {
  const grupos = getUserGroups();
  return grupos.some(g => String(g.id) === String(grupoId));
};

/**
 * Verifica se o usuário possui uma permissão pelo código.
 * @param {string} codigoPermissao
 * @returns {boolean}
 */
const hasPermission = (codigoPermissao) => {
  const permissoes = getPermissoes();
  return permissoes.some(p => p === codigoPermissao);
};

/**
 * Verifica se o usuário é administrador (pertence a algum grupo administrador).
 * @returns {boolean}
 */
const isInGrupoAdmin = () => {
    const grupos = getUserGroups();
    return grupos.some(g => g.isAdministrador);
};

/**
 * Verifica se o usuário tem isAdmin = true
 * @returns {boolean}
 */
const isAdmin = () => {
    const usuario = getUsuario();
    return usuario.isAdmin;
}

/**
 * Verifica se é um usuário gerente
 * @returns {boolean}
 */
const isUsuarioGerente = () => {
    const usuario = getUsuario();
    return usuario.isUsuarioGerente;
}

const authorizeService = {
  getUsuario,
  getUserGroups,
  isInGroup,
  getPermissoes,
  hasPermission,
  getUserId,
  isInGrupoAdmin,
  isAdmin,
  isUsuarioGerente
};

export default authorizeService;