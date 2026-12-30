using System.Collections.Generic;

/// <summary>
/// Translation tables. Add a language by extending <see cref="Languages"/> and each entry.
/// Lookup accepts the authored text or any translated form, so switching languages stays stable.
/// </summary>
public static class LocalizationCatalog
{
    public const string Portuguese = "pt-BR";
    public const string English = "en";

    public static readonly string[] Languages = { Portuguese, English };

    public struct Entry
    {
        public string id;
        public string pt;
        public string en;
        public string[] sources;
    }

    public static readonly Entry[] Entries =
    {
        E("start_game", "Iniciar jogo", "Start Game", "Start Game", "START GAME", "Iniciar jogo", "INICIAR JOGO"),
        E("controls", "Controles", "Controls", "Controls", "Controles"),
        E("credits", "Créditos", "Credits", "Credits", "Créditos"),
        E("close", "Fechar", "Close", "Close", "Fechar", "Close\n", "Close\r\n"),
        E("next_option", "Próxima\nopção", "Next\nOption", "Next\nOption", "Next Option", "Próxima\nopção"),
        E("select_option", "Selecionar\nopção", "Select\nOption", "Select\nOption", "Select Option", "Selecionar\nopção"),
        E("options", "Opções", "Options", "Options", "Opções"),
        E("other_games", "Conheça\noutros jogos", "Discover\nother games", "Discover\nother games", "Conheça\noutros jogos", "Conheça outros jogos", "Discover other games"),
        E("steer_left", "Virar\nesquerda", "Steer\nLeft", "Steer\nLeft", "Steer Left", "Virar\nesquerda"),
        E("steer_right", "Virar\ndireita", "Steer\nRight", "Steer\nRight", "Steer Right", "Virar\ndireita"),
        E("exit", "Sair", "Exit", "Exit", "EXIT", "Sair"),
        E("game", "Jogo", "Game", "Game", "Jogo"),
        E("ui", "Interface", "UI", "UI", "Interface"),
        E("play", "Jogar", "Play", "Play", "Jogar"),
        E("rescue", "Resgate", "Rescue", "Rescue", "Resgate"),
        E("pursuit", "Perseguição", "Pursuit", "Pursuit", "Perseguição"),
        E("fast_response", "Resposta rápida", "Fast Response", "Fast Response", "Resposta rápida"),
        E("go_to_duty", "Entrar em serviço", "Go to duty", "Go to duty", "Entrar em serviço"),
        E("career_points", "Pontos de carreira:", "Career Points:", "Career Points:", "Pontos de carreira:"),
        E("missions_done", "Missões concluídas:", "Missions done:", "Missions done:", "Missões concluídas:"),
        E("lost_points", "Pontos perdidos:", "Lost Points:", "Lost Points:", "Pontos perdidos:"),
        E("wanted", "Procurado", "Wanted", "Wanted", "Procurado"),
        E("continue", "Continuar", "Continue", "Continue", "Continuar"),
        E("mission_completed", "Missão concluída!", "Mission Completed!", "Mission Completed!", "Missão concluída!"),
        E("points", "Pontos:", "Points:", "Points:", "Pontos:"),
        E("speed_collected", "Velocidade coletada", "Speed Collected", "Speed Collected", "Velocidade coletada"),
        E("car_health", "Vida do carro", "Car Health", "Car Health", "Vida do carro"),
        E("you_failed", "Você falhou!", "You failed!", "You failed!", "Você falhou!"),
        E("hit_cars", "Carros\natingidos:", "Hit Cars:", "Hit Cars:", "Carros atingidos:", "Carros\natingidos:"),
        E("resume", "Continuar", "Resume", "Resume", "Continuar"),
        E("progress", "Progresso:", "Progress:", "Progress:", "Progresso:"),
        E("time", "Tempo:", "Time:", "Time:", "Tempo:"),
        E("total_enemy", "Total de\ninimigos:", "Total Enemy:", "Total Enemy:", "Total de inimigos:", "Total de\ninimigos:"),
        E("hits_in_boss", "Acertos no chefe:", "Hits in Boss:", "Hits in Boss:", "Acertos no chefe:"),
        E("status", "Status:", "Status:", "Status:"),
        E("roadblock", "BLOQUEIO", "ROADBLOCK", "ROADBLOCK", "BLOQUEIO"),
        E("far_bang", "LONGE!", "FAR!", "FAR!", "LONGE!"),
        E("risk", "RISCO", "RISK", "RISK", "RISCO"),
        E("far", "LONGE", "FAR", "FAR", "LONGE"),
        E("safe", "SEGURO", "SAFE", "SAFE", "SEGURO"),
        E("settings", "Configurações", "Settings", "Settings", "Configurações"),
        E("difficulty", "Dificuldade", "Difficulty", "Difficulty", "Dificuldade"),
        E("easy", "Fácil", "Easy", "Easy", "Fácil"),
        E("medium", "Média", "Medium", "Medium", "Média"),
        E("hard", "Difícil", "Hard", "Hard", "Difícil"),
        E("chaos", "Caos", "Chaos", "Chaos", "Caos"),
        E("language", "Idioma", "Language", "Language", "Idioma"),
        E("lang_pt", "Português (Brasil)", "Portuguese (Brazil)", "Português (Brasil)", "Portuguese (Brazil)"),
        E("lang_en", "Inglês", "English", "Inglês", "English"),
        E("quality", "Qualidade", "Quality", "Qualidade", "Quality"),
        E("quality_low", "Baixo", "Low", "Baixo", "Low"),
        E("quality_medium", "Médio", "Medium", "Médio", "Medium"),
        E("quality_high", "Alto", "High", "Alto", "High"),
        E("privacy", "Privacidade", "Privacy", "Privacy", "Privacidade"),
        E("privacy_open", "Abrir política online", "Open online policy", "Open online policy", "Abrir política online"),
        E("headline_speed", "Com veículos chegando a 70 milhas por hora, o congresso planeja mudar os limites de velocidade nas vias públicas.", "With vehicles reaching up to 70 miles per hour, congress plans to change speed limits on public roads.", "With vehicles reaching up to 70 miles per hour, congress plans to change speed limits on public roads."),
        E("headline_pete", "Bad Pete está circulando pela cidade", "Bad Pete is cruising around", "Bad Pete is cruising around", "Bad Pete está circulando pela cidade"),
        E("headline_reports", "Relatos sobre Bad Pete estão sendo recebidos de vários pontos da cidade.", "Reports about Bad Pete are being received from many places across town.", "Reports about the criminal are being received from many places across town.", "Relatos sobre o criminoso estão sendo recebidos de vários pontos da cidade.", "Reports about Bad Pete are being received from many places across town."),
        E("headline_kidnap", "Carros de resgate em alerta", "Rescue cars on alert", "Kidnappings increase", "Sequestros aumentam", "Rescue cars on alert", "Carros de resgate em alerta"),
        E("headline_racers", "Rachas fora de controle", "Street racers out of control", "Street racers out of control", "Rachas fora de controle"),
        E("headline_patrols", "Patrulhas policiais aumentam", "Police patrols increase", "Police patrols increase", "Patrulhas policiais aumentam"),
        E("headline_patrol_body", "A polícia está aumentando as patrulhas para manter as ruas tranquilas.", "Police officers are increasing patrols to keep the streets calm.", "Police officers are increasing patrols in order to catch troublemakers.", "Policiais estão aumentando as patrulhas para pegar encrenqueiros.", "Police officers are increasing patrols to keep the streets calm."),
        E("headline_forces", "As forças policiais vão agir para reduzir os casos; investigações estão em andamento.", "Police forces will act to mitigate cases, investigations are taking place.", "Police forces will act to mitigate cases, investigations are taking place."),
        E("tip_fast", "Complete as voltas. Evite muitas batidas e pegue os power-ups de velocidade.", "Complete the laps. Avoid too many crashes and grab speed power-ups.", "Complete the laps. Avoid too many crashes and grab speed power-ups."),
        E("tip_pursuit", "Pare todos os pilotos antes que o tempo acabe.", "Stop all the racers before time runs out.", "Take down all the racers before time runs out.", "Derrube todos os pilotos antes que o tempo acabe.", "Stop all the racers before time runs out."),
        E("tip_rescue", "Fique perto do carro de resgate — não bata nele. Escolte-o até o túnel.", "Stay close to the rescue car — don't hit it. Escort them to the tunnel.", "Stay close to the hostage car — don't hit it. Escort them to the tunnel.", "Fique perto do carro do refém — não bata nele. Escolte-o até o túnel.", "Stay close to the rescue car — don't hit it. Escort them to the tunnel."),
        E("tip_boss", "Encoste em Bad Pete para marcar pontos. Sobreviva até o fim da perseguição.", "Bump Bad Pete to score hits. Survive until the chase ends.", "Ram Bad Pete to land hits. Survive until you take him down.", "Bata em Bad Pete para acertar golpes. Sobreviva até derrotá-lo.", "Bump Bad Pete to score hits. Survive until the chase ends."),
        E("tip_default", "Fique atento.", "Stay sharp out there.", "Stay sharp out there.", "Fique atento."),
        E("tip_duty", "Uma missão aleatória já liberada. Fique atento!", "A random unlocked assignment. Stay sharp!", "A random unlocked assignment. Stay sharp!"),
        E("tip_bumper", "Para-choque — sofra menos dano nas batidas.", "Bumper — take less crash damage.", "Bumper — take less crash damage."),
        E("tip_bumper_lock", "Para-choque — libera com 7.000 pontos de carreira.", "Bumper — unlocks at 7,000 career points.", "Bumper — unlocks at 7,000 career points."),
        E("tip_shield", "Escudo — proteção extra no carro.", "Shield — extra protection on the car.", "Shield — extra protection on the car."),
        E("tip_shield_lock", "Escudo — libera com 15.000 pontos de carreira.", "Shield — unlocks at 15,000 career points.", "Shield — unlocks at 15,000 career points."),
        E("tip_secret", "Carro secreto — clique para alternar (azul = ligado, vermelho = desligado).", "Secret car — click to toggle (blue = on, red = off).", "Secret car — click to toggle (blue = on, red = off)."),
        E("tip_exit", "Sair — voltar ao menu principal.", "Exit — return to the main menu.", "Exit — return to the main menu."),
        E("tip_duty_btn", "Entrar em serviço — iniciar uma missão aleatória já liberada.", "Go to duty — start a random unlocked mission.", "Go to duty — start a random unlocked mission."),
        E("controls_help_pt", "Seta Direita (RB) / Seta Esquerda (LB)\n\nIniciar o jogo / Sair do jogo\n\nClique: Virar para Esquerda / Direita\n\nDuplo clique: Dash\n\nJuntas: Usar Poder", "Right Arrow (RB) / Left Arrow (LB)\n\nStart game / Exit game\n\nClick: Turn Left / Right\n\nDouble click: Dash\n\nTogether: Use Power", "Seta Direita (RB) / Seta Esquerda (LB)"),
        E("programming", "Programação:", "Programming:", "Programming:", "Programação:"),
        E("vehicles", "Veículos:", "Vehicles:", "Vehicles:", "Veículos:"),
        E("level_design", "Design de fases:", "Level Design:", "Level Design:", "Design de fases:"),
        E("main_character", "Personagem principal:", "Main Character:", "Main Character:", "Personagem principal:"),
        E("secondary_characters", "Personagens secundários:", "Secondary Characters:", "Secondary Characters:", "Personagens secundários:"),
        E("audio", "Áudio:", "Audio:", "Audio:", "Áudio:"),
        E("music", "Música:", "Music:", "Music:", "Música:"),
        E("textures", "Texturas:", "Textures:", "Textures:", "Texturas:"),
        E("effects", "Efeitos:", "Effects:", "Effects:", "Efeitos:"),
        E("models", "Modelos:", "Models:", "Models:", "Modelos:"),
        E("model_assets", "Assets de modelos:", "Model Assets:", "Model Assets:", "Assets de modelos:")
    };

    static Dictionary<string, Entry> lookup;

    static Entry E(string id, string pt, string en, params string[] sources)
    {
        return new Entry { id = id, pt = pt, en = en, sources = sources };
    }

    public static bool TryResolve(string text, out Entry entry)
    {
        EnsureLookup();
        entry = default;
        if (string.IsNullOrEmpty(text))
            return false;

        string key = Normalize(text);
        return lookup.TryGetValue(key, out entry);
    }

    public static string Translate(string text, string language)
    {
        if (!TryResolve(text, out Entry entry))
            return TranslateEmbedded(text, language);

        return language == English ? entry.en : entry.pt;
    }

    public static string TranslateEmbedded(string text, string language)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            string trimmed = lines[lineIndex].Trim();
            if (trimmed.Length == 0)
                continue;
            if (!TryResolve(trimmed, out Entry entry))
                continue;

            string replacement = language == English ? entry.en : entry.pt;
            int start = lines[lineIndex].IndexOf(trimmed, System.StringComparison.Ordinal);
            if (start >= 0)
                lines[lineIndex] = lines[lineIndex].Substring(0, start) + replacement + lines[lineIndex].Substring(start + trimmed.Length);
        }

        return string.Join("\n", lines);
    }

    public static string Normalize(string text)
    {
        return text.Replace("\r\n", "\n").Replace('\r', '\n').Trim();
    }

    static void EnsureLookup()
    {
        if (lookup != null)
            return;

        lookup = new Dictionary<string, Entry>();
        for (int i = 0; i < Entries.Length; i++)
        {
            Entry entry = Entries[i];
            Add(entry.pt, entry);
            Add(entry.en, entry);
            if (entry.sources == null)
                continue;
            for (int s = 0; s < entry.sources.Length; s++)
                Add(entry.sources[s], entry);
        }
    }

    static void Add(string key, Entry entry)
    {
        if (string.IsNullOrEmpty(key))
            return;
        string normalized = Normalize(key);
        if (!lookup.ContainsKey(normalized))
            lookup.Add(normalized, entry);
    }
}
