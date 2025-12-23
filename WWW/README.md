# React + Vite

This template provides a minimal setup to get React working in Vite with HMR and some ESLint rules.

Currently, two official plugins are available:

- [@vitejs/plugin-react](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react) uses [Babel](https://babeljs.io/) (or [oxc](https://oxc.rs) when used in [rolldown-vite](https://vite.dev/guide/rolldown)) for Fast Refresh
- [@vitejs/plugin-react-swc](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react-swc) uses [SWC](https://swc.rs/) for Fast Refresh

## React Compiler

The React Compiler is not enabled on this template because of its impact on dev & build performances. To add it, see [this documentation](https://react.dev/learn/react-compiler/installation).

## Expanding the ESLint configuration

If you are developing a production application, we recommend using TypeScript with type-aware lint rules enabled. Check out the [TS template](https://github.com/vitejs/vite/tree/main/packages/create-vite/template-react-ts) for information on how to integrate TypeScript and [`typescript-eslint`](https://typescript-eslint.io) in your project.

Разработать клиентскую часть для web API из предыдущей работы. Желательно реализовать поддержку всех запросов к серверной части.

## Подготовительная часть:
Установить nodejs и npm (входит в дистрибутив nodejs) .
Установить vs code (или другую ide) с расширением angular schematics.
Создать проект.

## Основная часть:
1. добавить базовые элементы страницы: header (с векторным логотипом), footer, menu;
2. добавить форму авторизации с валидацией;
3. добавить возможность отображения основного содержимого сайта как в виде таблицы с сотировками, так и в виде карточек с информацией;
4. добавить фильтры/поиск данных;
5. добавить форму добавления/редактирования данных с валидацией:
6. использование рутинга.
7. Для дизайна есть смысл использовать библиотеки компонентов.
8. Код загрузить на github. При необходимости в репозитории обновить серверную часть.