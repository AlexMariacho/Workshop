# Workshop

## Unity

- **Версия Unity:** 6000.3.5f2

## MCP Server

Проект использует [MCP for Unity](https://github.com/CoplayDev/unity-mcp) (`com.coplaydev.unity-mcp`) — MCP-сервер для взаимодействия AI-агентов с Unity Editor. Подключается через git URL в `Packages/manifest.json`.

## Ветки с результатами работы нейросети

- [`generation/ezplan_deepseek_v4_Pro_Max`](https://github.com/Funzen/Workshop/tree/generation/ezplan_deepseek_v4_Pro_Max) — результат работы нейросети (DeepSeek V4 Pro Max) с базовой, не очень качественной документацией.
- [`generation/deepplan_deepseek_v4_Pro_Max`](https://github.com/Funzen/Workshop/tree/generation/deepplan_deepseek_v4_Pro_Max) — результат работы нейросети (DeepSeek V4 Pro Max) с переработанной, улучшенной документацией.
- [`generation/oneshot`](https://github.com/Funzen/Workshop/tree/generation/oneshot) — попытка DeepSeek выполнить всю генерацию за один промпт (one-shot подход).

## AI Notebook

- [AI Notebook](https://funzen.slite.page/p/2eH_1HjOCous0W/AI-Notebook) - база знаний и заметки по работе с AI-агентами.

## AI_AGENT_PROJECT_SETUP.md

`AI_AGENT_PROJECT_SETUP.md` - инструкция для первичной настройки нового или пустого Unity-проекта с помощью AI-агента.

Файл описывает:

- какой первый вопрос агент должен задать перед созданием структуры проекта;
- базовую структуру `Assets/<GameName>/` и `Doc/`;
- назначение memory bank в `Doc`;
- правила создания `AGENTS.md`, `.gitignore` и `.agentignore`;
- подход к ADR-документам;
- подключение MCP for Unity;
- безопасный cleanup стандартных template/tutorial-файлов Unity.
