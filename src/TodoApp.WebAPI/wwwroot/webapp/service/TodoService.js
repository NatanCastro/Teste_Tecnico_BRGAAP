sap.ui.define([], () => {
  "use strict";

  const syncTodosRoute = "/api/todos/sync";
  const todosRoute = "/api/todos";

  return {
    async syncTodos() {
      return fetch(syncTodosRoute, {
        method: "POST",
      }).then((response) => response.json());
    },

    async getTodos(oSearchParams = {}) {
      const params = new URLSearchParams();

      for (const key in oSearchParams) {
        params.append(key, oSearchParams[key]);
      }

      const url = `${todosRoute}${params.toString() ? `?${params.toString()}` : ""}`;
      return fetch(url).then((response) => response.json());
    },

    async getTodoById(id) {
      const url = `${todosRoute}/${id}`;
      return fetch(url).then((response) => response.json());
    },

    async toggleTodoCompletedStatus(id, completed) {
      const url = `${todosRoute}/${id}`;
      return fetch(url, {
        method: "PUT",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({ completed }),
      }).then((response) => response.json());
    },
  };
});
