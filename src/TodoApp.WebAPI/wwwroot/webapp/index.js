sap.ui.define(["sap/ui/core/ComponentContainer"], (ComponentContainer) => {
  "use strict";

  new ComponentContainer({
    name: "todoapp",
    settings: {
      id: "todoapp",
    },
    async: true,
  }).placeAt("content");
});
