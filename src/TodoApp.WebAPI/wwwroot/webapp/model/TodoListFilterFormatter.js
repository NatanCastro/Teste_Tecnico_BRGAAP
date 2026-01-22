sap.ui.define([], () => {
  "use strict";

  return {
    orderByFormatter(sOrderBy) {
      const oResourceBundle = this.getOwnerComponent()
        .getModel("i18n")
        .getResourceBundle();

      switch (sOrderBy) {
        case "id":
          return oResourceBundle.getText("todoList.orderBy.id");
        case "title":
          return oResourceBundle.getText("todoList.orderBy.title");
        case "userId":
          return oResourceBundle.getText("todoList.orderBy.userId");
        case "completed":
          return oResourceBundle.getText("todoList.orderBy.completed");
        default:
          return sOrderBy;
      }
    },

    sortByFormatter(sSortBy) {
      const oResourceBundle = this.getOwnerComponent()
        .getModel("i18n")
        .getResourceBundle();

      switch (sSortBy) {
        case "asc":
          return oResourceBundle.getText("todoList.sortBy.ascending");
        case "desc":
          return oResourceBundle.getText("todoList.sortBy.descending");
        default:
          return sSortBy;
      }
    },
  };
});
