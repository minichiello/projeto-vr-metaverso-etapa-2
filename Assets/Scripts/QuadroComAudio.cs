using UnityEngine;
using System.Collections;

/// <summary>
/// Sistema de áudio automático para quadros de museu
/// Toca narração quando o jogador se aproxima
/// Autor: Gerson Minichiello
/// </summary>
public class QuadroComAudio : MonoBehaviour
{
    [Header("🔊 Configurações de Áudio")]
    [Tooltip("Narração que toca ao se aproximar do quadro")]
    public AudioClip audioNarracao;

    [Tooltip("Volume da narração (0 a 1)")]
    [Range(0f, 1f)]
    public float volume = 0.8f;

    [Tooltip("Tempo de fade in/out do áudio em segundos")]
    public float tempoFade = 1.5f;

    [Header("📏 Configurações de Proximidade")]
    [Tooltip("Distância para ativar o áudio (em metros)")]
    public float distanciaAtivacao = 2.5f;

    [Header("📝 Informações da Obra (Opcional)")]
    [Tooltip("Nome da obra de arte")]
    public string nomeObra = "Obra sem título";

    [Tooltip("Nome do artista")]
    public string nomeArtista = "Artista desconhecido";

    [Tooltip("Ano da obra")]
    public int anoObra = 2024;

    // Variáveis privadas
    private AudioSource audioSource;
    private bool jogadorProximo = false;
    private bool audioTocando = false;
    private Coroutine fadeCoroutine;

    /// <summary>
    /// Inicialização do componente
    /// </summary>
    void Start()
    {
        ConfigurarAudio();
        ConfigurarZonaDeProximidade();

        Debug.Log($"✅ Quadro '{nomeObra}' configurado com áudio de proximidade.");
    }

    /// <summary>
    /// Configura o sistema de áudio
    /// </summary>
    void ConfigurarAudio()
    {
        // Adiciona AudioSource se não existir
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Configurações do AudioSource
        audioSource.clip = audioNarracao;
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 1.0f; // Som 3D (importante para VR)
        audioSource.volume = 0f; // Começa mudo (para fade in)
        audioSource.minDistance = 1f;
        audioSource.maxDistance = 10f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;

        // Verifica se o áudio foi configurado
        if (audioNarracao == null)
        {
            Debug.LogWarning($"⚠️ Áudio não configurado para '{nomeObra}'!");
        }
    }

    /// <summary>
    /// Configura a zona de proximidade (trigger)
    /// </summary>
    void ConfigurarZonaDeProximidade()
    {
        // Verifica se já existe um Sphere Collider
        SphereCollider trigger = GetComponent<SphereCollider>();

        if (trigger == null)
        {
            // Cria automaticamente se não existir
            trigger = gameObject.AddComponent<SphereCollider>();
            Debug.Log($"🔧 Sphere Collider criado automaticamente para '{nomeObra}'");
        }

        // Configura como trigger
        trigger.isTrigger = true;
        trigger.radius = distanciaAtivacao;

        Debug.Log($"📏 Zona de proximidade configurada: {distanciaAtivacao}m de raio");
    }

    /// <summary>
    /// Detecta quando o jogador ENTRA na zona de proximidade
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        // Verifica se é o jogador (tag "Player" ou "MainCamera")
        if (other.CompareTag("Player") || other.CompareTag("MainCamera"))
        {
            jogadorProximo = true;
            IniciarAudio();

            Debug.Log($"👤 Jogador se aproximou de '{nomeObra}' - Iniciando narração...");
        }
    }

    /// <summary>
    /// Detecta quando o jogador SAI da zona de proximidade
    /// </summary>
    void OnTriggerExit(Collider other)
    {
        // Verifica se é o jogador
        if (other.CompareTag("Player") || other.CompareTag("MainCamera"))
        {
            jogadorProximo = false;
            PararAudio();

            Debug.Log($"👤 Jogador se afastou de '{nomeObra}' - Parando narração...");
        }
    }

    /// <summary>
    /// Inicia a reprodução do áudio com fade in
    /// </summary>
    void IniciarAudio()
    {
        // Verifica se o áudio está configurado
        if (audioNarracao == null)
        {
            Debug.LogError($"❌ Não é possível tocar áudio: AudioClip não configurado em '{nomeObra}'!");
            return;
        }

        // Se já estiver tocando, não faz nada
        if (audioTocando)
        {
            return;
        }

        // Marca como tocando
        audioTocando = true;

        // Inicia a reprodução
        audioSource.Play();

        // Para qualquer fade anterior
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        // Inicia fade in (volume 0 → volume configurado)
        fadeCoroutine = StartCoroutine(FadeVolume(0f, volume, tempoFade));

        // Mostra informações no console
        MostrarInformacoes();
    }

    /// <summary>
    /// Para a reprodução do áudio com fade out
    /// </summary>
    void PararAudio()
    {
        // Se não estiver tocando, não faz nada
        if (!audioTocando)
        {
            return;
        }

        // Para qualquer fade anterior
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        // Inicia fade out (volume atual → 0)
        fadeCoroutine = StartCoroutine(FadeVolume(audioSource.volume, 0f, tempoFade));

        // Marca como não tocando
        audioTocando = false;
    }

    /// <summary>
    /// Coroutine que faz o fade in/out do volume
    /// </summary>
    IEnumerator FadeVolume(float volumeInicial, float volumeFinal, float duracao)
    {
        float tempoDecorrido = 0f;

        // Loop de fade
        while (tempoDecorrido < duracao)
        {
            tempoDecorrido += Time.deltaTime;

            // Calcula o volume interpolado
            float t = tempoDecorrido / duracao;
            audioSource.volume = Mathf.Lerp(volumeInicial, volumeFinal, t);

            yield return null;
        }

        // Garante que o volume final seja exato
        audioSource.volume = volumeFinal;

        // Se o fade foi para 0, para a reprodução
        if (volumeFinal == 0f)
        {
            audioSource.Stop();
            Debug.Log($"⏸️ Áudio de '{nomeObra}' parado (fade out completo).");
        }
    }

    /// <summary>
    /// Mostra informações da obra no console (para debug)
    /// </summary>
    void MostrarInformacoes()
    {
        Debug.Log("═══════════════════════════════════════");
        Debug.Log($"🎨 OBRA: {nomeObra}");
        Debug.Log($"👤 ARTISTA: {nomeArtista}");
        Debug.Log($"📅 ANO: {anoObra}");
        Debug.Log($"⏱️ DURAÇÃO DO ÁUDIO: {audioNarracao.length:F1} segundos");
        Debug.Log("═══════════════════════════════════════");
    }

    /// <summary>
    /// Desenha a zona de proximidade no editor (visualização)
    /// </summary>
    void OnDrawGizmosSelected()
    {
        // Desenha esfera verde semi-transparente mostrando a zona de ativação
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
        Gizmos.DrawSphere(transform.position, distanciaAtivacao);

        // Desenha wireframe da esfera
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, distanciaAtivacao);
    }
}
