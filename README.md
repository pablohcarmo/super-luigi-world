# Super Luigi World

Projeto educacional de plataforma em **2D**, desenvolvido durante meu período de aprendizado com a Unity e C#. Reúne cenas isoladas para explorar animações e mecânicas de plataforma com recursos de *Super Mario World*.

## O projeto

As cenas exploram diferentes estados do personagem, como repouso, caminhada, salto, agachamento e natação, além de versões pequena e grande do Luigi. Os scripts incluem coleta de moedas, cogumelos, blocos interativos, diálogos, inimigos e passagem por canos.

O acervo representa experimentos de aprendizado, não um jogo completo. A presença de uma mecânica no código não significa que ela esteja concluída ou funcionando em todas as cenas.

| Contexto | Ação | Controle no código |
| --- | --- | --- |
| Personagem | Mover lateralmente | Eixo `Horizontal` do Input Manager |
| Personagem | Agachar ou entrar em um cano compatível | Direção negativa do eixo `Vertical` |
| Personagem | Saltar ou nadar | Botão `Jump` do Input Manager |
| Tela inicial | Abrir a cena `game` | P |
| Diálogo aberto | Fechar o diálogo | C |
| Fim de jogo | Voltar à tela inicial | C |
| Fim de jogo | Reiniciar na cena `game` | R |

Os controles dependem das configurações do Input Manager e dos componentes presentes em cada cena.

## Aprendizado e implementação

- Organização de cenas, prefabs e componentes da Unity.
- Controle com `Rigidbody2D`, detecção de chão, colisões e mudança de direção.
- Animações com `Animator`, parâmetros de movimento e camadas para os estados pequeno e grande.
- Troca de colisores ao agachar e ao mudar o tamanho do personagem.
- Coleta de moedas e cogumelos, contagem de vidas e interação com blocos.
- Experimentos com movimento de inimigos, dano, natação e deslocamento por canos.
- Interface com Unity UI (uGUI), temporizador, diálogos, reprodução de áudio e transições entre cenas.

O projeto preserva a implementação de estudo e suas limitações. Não representa uma arquitetura atualizada de jogos, e seu funcionamento não foi validado nesta preparação para publicação.

## Versão da Unity

O arquivo `ProjectSettings/ProjectVersion.txt` registra a **Unity 5.3.6f1**. Os scripts utilizam APIs antigas, como `Application.LoadLevel` e `Rigidbody2D.velocity`; abrir o projeto em versões mais recentes pode exigir adaptações.

Para explorar o acervo, abra o projeto pelo Unity Hub com um Editor compatível e selecione uma cena em `Assets/Scenes/`. A compatibilidade com versões atuais da Unity não foi testada.

## Estrutura do projeto

- `Assets/Scripts/`: código C# dos experimentos.
- `Assets/Scenes/`: cenas `mainScreen`, `game`, `game2`, `game3` e `gameOver`.
- `Assets/Prefab/` e `Assets/Animations/`: objetos reutilizáveis, clipes e controladores de animação.
- `Assets/Sprites/`, `Assets/Tileset/`, `Assets/Textures/`, `Assets/Materials/` e `Assets/Screens/`: recursos visuais.
- `Assets/Sound FX/` e `Assets/Fonts/`: áudios e fontes.
- `ProjectSettings/`: configurações da Unity.

A pasta `Library/`, os arquivos temporários, os builds e os arquivos gerados pelas IDEs são excluídos do controle de versão pelo `.gitignore`. Os arquivos `.meta` dos recursos devem ser preservados para manter as referências da Unity.

## Autoria, recursos e licença

Este é um estudo educacional independente, sem vínculo, patrocínio ou endosso da Nintendo. Os personagens, sprites, músicas e efeitos sonoros provenientes de *Super Mario World* pertencem à Nintendo e/ou aos respectivos titulares e não foram criados por mim. Fontes e outros recursos também podem ter origem em terceiros.

A licença [MIT](LICENSE) se aplica **somente ao código C# original de minha autoria em `Assets/Scripts/`**. Ela não concede direitos sobre personagens, sprites, imagens, fontes, músicas, efeitos sonoros ou builds que incluam esses materiais.

A presença desses recursos no repositório não representa autorização de uso ou redistribuição. As permissões dos respectivos titulares devem ser verificadas antes de reutilizar os materiais ou publicar builds.
