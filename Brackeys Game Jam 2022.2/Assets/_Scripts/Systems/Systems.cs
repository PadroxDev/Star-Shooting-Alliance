/// <summary>
/// Don't specifically need anything here other than the fast it's persistent.
/// I like to keep one main object which is never killed, with sub_systems as children.
/// </summary>
namespace Padrox { public class Systems : PersistentSingleton<Systems> { } }