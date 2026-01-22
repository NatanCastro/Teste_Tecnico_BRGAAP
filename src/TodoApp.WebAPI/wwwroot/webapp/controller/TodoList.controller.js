sap.ui.define(
  [
    "sap/ui/core/mvc/Controller",
    "sap/ui/model/json/JSONModel",
    "sap/m/MessageBox",
    "todoapp/service/TodoService",
    "todoapp/model/TodoListFilterFormatter",
  ],
  (Controller, JSONModel, MessageBox, TodoService, formatter) => {
    "use strict";

    const pageSizeData = [10, 20, 50];

    const orderByColumn = ["id", "title", "userId", "completed"];

    const sortByTypes = ["asc", "desc"];

    return Controller.extend("todoapp.controller.TodoList", {
      formatter: formatter,

      onInit() {
        const view = this.getView();

        view.addStyleClass(this.getOwnerComponent().getContentDensityClass());

        this.todoItemsModel = new JSONModel([]);
        view.setModel(this.todoItemsModel, "todos");

        const pageSizeModel = new JSONModel(pageSizeData);
        view.setModel(pageSizeModel, "pageSize");

        const orderColumnModel = new JSONModel(orderByColumn);
        view.setModel(orderColumnModel, "orderColumn");

        const sortTypeModel = new JSONModel(sortByTypes);
        view.setModel(sortTypeModel, "sortType");

        this.paginationModel = new JSONModel({
          query: "",
          pageNumber: 1,
          pageSize: 10,
          orderBy: "id",
          sortBy: "asc",
          minPage: 1,
          totalPages: 1,
          totalItems: 0,
        });
        view.setModel(this.paginationModel, "pagination");

        const oRouter = this.getOwnerComponent().getRouter();
        oRouter
          .getRoute("overview")
          .attachPatternMatched(this.onPatternMatched, this);
      },

      onPatternMatched(oEvent) {
        const oArgs = oEvent.getParameter("arguments");
        const currentParams = this.paginationModel.getData();

        let iPageNumber = Number(oArgs.pageNumber ?? currentParams.pageNumber);
        let iPageSize = Number(oArgs.pageSize ?? currentParams.pageSize);

        // Validate page number
        if (iPageNumber < 1) {
          iPageNumber = 1;
        }

        // Validate page size
        if (iPageSize < 10) {
          iPageSize = 10;
        } else if (iPageSize > 100) {
          iPageSize = 100;
        }

        this.paginationModel.setData({
          query: oArgs.query ?? currentParams.query,
          sortBy: oArgs.sortBy ?? currentParams.sortBy,
          orderBy: oArgs.orderBy ?? currentParams.orderBy,
          pageNumber: iPageNumber,
          pageSize: iPageSize,
          minPage: 1,
          totalPages: currentParams.totalPages,
          totalItems: currentParams.totalItems,
        });

        this.todoItemsModel.setData([]);
        this._fetchTodos();
      },

      _fetchTodos() {
        const view = this.getView();
        const todoItemsModel = this.todoItemsModel;
        const paginationModel = this.paginationModel;

        view.setBusy(true);

        const params = {
          query: paginationModel.getProperty("/query"),
          pageNumber: paginationModel.getProperty("/pageNumber"),
          pageSize: paginationModel.getProperty("/pageSize"),
          orderBy: paginationModel.getProperty("/orderBy"),
          sortBy: paginationModel.getProperty("/sortBy"),
        };

        TodoService.getTodos(params)
          .then(function (oResponse) {
            todoItemsModel.setData(oResponse.items);
            todoItemsModel.refresh(true);

            paginationModel.setProperty("/totalPages", oResponse.totalPages);
            paginationModel.setProperty("/totalItems", oResponse.totalCount);
          })
          .catch(function (error) {
            console.error("Error fetching todos:", error);
          })
          .finally(function () {
            view.setBusy(false);
          });
      },

      _filterDebounce: null,

      onSearchTodos(oEvent) {
        if (this._filterDebounce) {
          clearTimeout(this._filterDebounce);
        }

        const sQuery =
          oEvent.getParameter("query") || oEvent.getParameter("newValue");

        this._filterDebounce = setTimeout(() => {
          this.paginationModel.setProperty("/query", sQuery);
          this.paginationModel.setProperty("/pageNumber", 1);
          this._fetchTodos();
        }, 300);
      },

      onPressPreviousPage() {
        const currentPage = this.paginationModel.getProperty("/pageNumber");
        if (currentPage > 1) {
          this.paginationModel.setProperty("/pageNumber", currentPage - 1);
          this._fetchTodos();
        }
      },

      onPressNextPage() {
        const currentPage = this.paginationModel.getProperty("/pageNumber");
        const totalPages = this.paginationModel.getProperty("/totalPages");
        if (currentPage < totalPages) {
          this.paginationModel.setProperty("/pageNumber", currentPage + 1);
          this._fetchTodos();
        }
      },

      onSelectChangePaginationData(oEvent) {
        const sSelectedKey = oEvent.getParameter("selectedItem").getKey();
        const sId = oEvent.getSource().getId();

        this.paginationModel.setProperty("/pageNumber", 1);

        if (sId.includes("pageSize")) {
          this.paginationModel.setProperty("/pageSize", Number(sSelectedKey));
        } else if (sId.includes("orderColumn")) {
          this.paginationModel.setProperty("/orderBy", sSelectedKey);
        } else if (sId.includes("sortType")) {
          this.paginationModel.setProperty("/sortBy", sSelectedKey);
        }

        this._fetchTodos();
      },

      onSincronizeDataButtonPress() {
        MessageBox.confirm(
          this.getView()
            .getModel("i18n")
            .getResourceBundle()
            .getText("todoList.syncConfirmMessage"),
          {
            title: this.getView()
              .getModel("i18n")
              .getResourceBundle()
              .getText("todoList.syncConfirmTitle"),
            onClose: (oAction) => {
              if (oAction === MessageBox.Action.OK) {
                const view = this.getView();
                view.setBusy(true);

                TodoService.syncTodos()
                  .then(() => {
                    this._fetchTodos();
                  })
                  .catch(() => {
                    view.setBusy(false);
                  });
              }
            },
          },
        );
      },

      onPress(oEvent) {
        const oItem = oEvent.getSource();
        const oRouter = this.getOwnerComponent().getRouter();

        const oData = oItem.getBindingContext("todos").getObject();
        const id = oData.id;

        oRouter.navTo("detail", {
          todoPath: encodeURIComponent(id),
        });
      },
    });
  },
);
