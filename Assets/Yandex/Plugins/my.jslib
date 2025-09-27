mergeInto(LibraryManager.library, {

  Hello: function () {
    window.alert("Hello, world!");
    console.log("Hi");
  },

  GivePlayerData: function () {
    myGameInstance.SendMessage("Yandex", "SetName", player.getName());
    myGameInstance.SendMessage("Yandex", "SetName", player.getPhoto("medium");
  },
});