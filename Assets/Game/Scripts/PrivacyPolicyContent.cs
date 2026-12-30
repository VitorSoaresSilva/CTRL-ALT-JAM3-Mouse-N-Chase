/// <summary>
/// In-app privacy policy for Mouse 'n Chase. Host the same text at a public HTTPS URL
/// and paste that URL into Play Console.
/// </summary>
public static class PrivacyPolicyContent
{
    public const string HostedUrl = "";

    public static string Title =>
        LocalizationService.CurrentLanguage == LocalizationCatalog.English
            ? "Privacy Policy"
            : "Política de Privacidade";

    public static string Body =>
        LocalizationService.CurrentLanguage == LocalizationCatalog.English
            ? English
            : Portuguese;

    const string Portuguese =
        "Política de Privacidade — Mouse 'n Chase\n\n" +
        "Code IT Game Studio oferece o jogo Mouse 'n Chase para jogadores de 6 a 15 anos.\n\n" +
        "Não pedimos nome, e-mail, telefone, localização precisa nem conta. Progresso, idioma e opções ficam só no aparelho e saem quando o jogo é desinstalado.\n\n" +
        "O jogo mostra anúncios da Unity LevelPlay e da Unity Ads. Todos os usuários recebem tratamento infantil: os anúncios não são personalizados e o identificador de publicidade do Android não é usado.\n\n" +
        "Esses serviços de anúncio podem processar dados técnicos limitados, como o tipo de aparelho e interações com o anúncio, para exibir e medir anúncios adequados a crianças.\n\n" +
        "O Google Play pode processar instalação, atualização e licença como parte da distribuição do app.\n\n" +
        "Dúvidas de privacidade: use o e-mail de contato publicado na página do jogo na Google Play.\n\n" +
        "Esta política pode ser atualizada. A versão vigente é a publicada na página da loja e neste jogo.";

    const string English =
        "Privacy Policy — Mouse 'n Chase\n\n" +
        "Code IT Game Studio offers Mouse 'n Chase for players ages 6 to 15.\n\n" +
        "We do not ask for a name, email, phone number, precise location, or account. Progress, language, and settings stay on the device and are removed when the game is uninstalled.\n\n" +
        "The game shows ads from Unity LevelPlay and Unity Ads. Every user is treated as a child audience: ads are not personalized and the Android advertising ID is not used.\n\n" +
        "Those ad services may process limited technical data, such as device type and ad interactions, to show and measure child-appropriate ads.\n\n" +
        "Google Play may process install, update, and license data as part of distributing the app.\n\n" +
        "Privacy questions: use the contact email published on the game's Google Play listing.\n\n" +
        "This policy may be updated. The current version is the one published on the store listing and in this game.";
}
