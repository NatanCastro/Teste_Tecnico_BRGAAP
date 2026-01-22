sap.ui.define(["sap/ui/core/mvc/Controller"], (Controller) => {
  "use strict";

  return Controller.extend("todoapp.controller.App", {
    onInit() {
      this.getView().addStyleClass(
        this.getOwnerComponent().getContentDensityClass(),
      );
    },
  });
});
