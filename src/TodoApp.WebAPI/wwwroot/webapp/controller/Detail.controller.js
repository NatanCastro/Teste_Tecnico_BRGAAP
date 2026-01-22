sap.ui.define(
  [
    "sap/ui/core/mvc/Controller",
    "sap/ui/core/routing/History",
    "sap/ui/model/json/JSONModel",
    "todoapp/service/TodoService",
  ],
  (Controller, History, JSONModel, TodoService) => {
    "use strict";

    return Controller.extend("todoapp.controller.Detail", {
      onInit() {
        const view = this.getView();

        this.todoModel = new JSONModel();
        view.setModel(this.todoModel, "todo");

        const oRouter = this.getOwnerComponent().getRouter();
        oRouter
          .getRoute("detail")
          .attachPatternMatched(this.onObjectMatched, this);
      },

      onObjectMatched(oEvent) {
        const todoId = window.decodeURIComponent(
          oEvent.getParameter("arguments").todoPath,
        );

        const view = this.getView();
        const todoModel = this.todoModel;

        view.setBusy(true);

        TodoService.getTodoById(todoId)
          .then(function (todo) {
            console.log("Fetched todo detail:", todo);
            todoModel.setData(todo);
            todoModel.refresh(true);
          })
          .catch(function (error) {
            console.error("Error fetching todo:", error);
          })
          .finally(function () {
            view.setBusy(false);
          });
      },

      onNavBack() {
        const oHistory = History.getInstance();
        const sPreviousHash = oHistory.getPreviousHash();

        if (sPreviousHash !== undefined) {
          window.history.go(-1);
        } else {
          const oRouter = this.getOwnerComponent().getRouter();
          oRouter.navTo("overview", {}, true);
        }
      },

      onToggleCompleted(oEvent) {
        const bCompleted = oEvent.getParameter("state");
        const todoId = this.todoModel.getProperty("/id");
        const view = this.getView();
        const todoModel = this.todoModel;

        view.setBusy(true);

        TodoService.toggleTodoCompletedStatus(todoId, bCompleted)
          .then(function (updatedTodo) {
            todoModel.setData(updatedTodo);
            todoModel.refresh(true);
          })
          .catch(function (error) {
            console.error("Error updating todo:", error);
            // Revert the switch state on error
            todoModel.setProperty("/completed", !bCompleted);
          })
          .finally(function () {
            view.setBusy(false);
          });
      },
    });
  },
);
