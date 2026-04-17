window.mapInterop = (function () {
  let map = null;
  let mapContainerId = null;
  let markerLayer = null;
  let routeLayer = null;
  let pickPointLayer = null;
  let satLayer = null;
  let streetsLayer = null;
  let labelsLayer = null;
  let activeBase = "sat";
  let dotNetRef = null;
  const markersById = new Map();
  let popupDetailsHandlerBound = false;

  function requestPlaceDetails(placeId) {
    if (!dotNetRef || !placeId) return;
    dotNetRef.invokeMethodAsync("OnMarkerDetailsClicked", String(placeId)).catch(function (err) {
      console.error("[mapInterop] OnMarkerDetailsClicked failed", err);
    });
  }

  function ensurePopupDetailsHandler() {
    if (popupDetailsHandlerBound || !map) return;
    const container = map.getContainer();
    if (!container) return;
    popupDetailsHandlerBound = true;
    container.addEventListener(
      "click",
      function (ev) {
        const btn = ev.target && ev.target.closest
          ? ev.target.closest(".map-popup-details-btn")
          : null;
        if (!btn) return;
        ev.preventDefault();
        ev.stopPropagation();
        if (typeof ev.stopImmediatePropagation === "function") {
          ev.stopImmediatePropagation();
        }
        requestPlaceDetails(btn.getAttribute("data-place-id"));
      },
      true
    );
  }

  function bindPopupInteraction(marker) {
    marker.on("popupopen", function () {
      setTimeout(function () {
        const popup = marker.getPopup();
        const el = popup && popup.getElement();
        if (!el || typeof L === "undefined" || !L.DomEvent) return;
        L.DomEvent.disableClickPropagation(el);
        L.DomEvent.disableScrollPropagation(el);
        const content = el.querySelector(".leaflet-popup-content");
        if (content) {
          L.DomEvent.disableClickPropagation(content);
        }
      }, 0);
    });
  }

  function destroyMap() {
    if (!map) return;
    map.off("click");
    map.remove();
    map = null;
    mapContainerId = null;
    markerLayer = null;
    routeLayer = null;
    pickPointLayer = null;
    markersById.clear();
    popupDetailsHandlerBound = false;
  }

  function ensureMap(containerId, lat, lon, zoom) {
    const el = document.getElementById(containerId);
    if (!el || typeof L === "undefined") return;

    if (map && mapContainerId === containerId) return;

    if (map) destroyMap();

    satLayer = L.tileLayer(
      "https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}",
      { attribution: "Tiles © Esri", maxZoom: 19 }
    );
    streetsLayer = L.tileLayer(
      "https://{s}.basemaps.cartocdn.com/rastertiles/voyager/{z}/{x}/{y}{r}.png",
      { attribution: "© OSM, CARTO", maxZoom: 19 }
    );
    labelsLayer = L.tileLayer(
      "https://services.arcgisonline.com/ArcGIS/rest/services/Reference/World_Boundaries_and_Places/MapServer/tile/{z}/{y}/{x}",
      { maxZoom: 19, opacity: 0.85 }
    );

    map = L.map(el, { center: [lat, lon], zoom: zoom, layers: [satLayer, labelsLayer] });
    mapContainerId = containerId;
    markerLayer = L.layerGroup().addTo(map);
    routeLayer = L.layerGroup().addTo(map);
    pickPointLayer = L.layerGroup().addTo(map);

    map.on("click", function (e) {
      if (dotNetRef) {
        dotNetRef.invokeMethodAsync("OnMapClicked", e.latlng.lat, e.latlng.lng);
      }
    });
    ensurePopupDetailsHandler();
  }

  function createMarkerIcon(color, isSelected) {
    const size = isSelected ? 26 : 18;
    const anchor = size / 2;
    const ring = isSelected ? "box-shadow:0 0 0 3px #fff,0 0 0 6px #7ddecf;" : "";
    return L.divIcon({
      className: "map-marker-icon" + (isSelected ? " map-marker-selected" : ""),
      html: "<span style=\"background:" + color + ";width:" + size + "px;height:" + size + "px;border:2px solid #fff;" + ring + "\"></span>",
      iconSize: [size, size],
      iconAnchor: [anchor, anchor],
    });
  }

  function createPickPointIcon() {
    return L.divIcon({
      className: "map-pick-point-icon",
      html: '<span style="background:#e53935;width:16px;height:16px;border:3px solid #fff;box-shadow:0 0 0 2px #e53935;border-radius:50%;"></span>',
      iconSize: [22, 22],
      iconAnchor: [11, 11],
    });
  }

  function escapeHtml(text) {
    return String(text || "")
      .replace(/&/g, "&amp;")
      .replace(/</g, "&lt;")
      .replace(/"/g, "&quot;");
  }

  function formatPopup(id, name, rating, detailsLabel) {
    const ratingText =
      rating !== null && rating !== undefined && rating !== ""
        ? `<br/><small>★ ${rating}</small>`
        : "";
    const label = escapeHtml(detailsLabel || "Szczegóły");
    const safeId = escapeHtml(id);
    const safeName = escapeHtml(name);
    return (
      `<div class="map-marker-popup">` +
      `<strong>${safeName}</strong>${ratingText}` +
      `<br/><button type="button" class="map-popup-details-btn" data-place-id="${safeId}"` +
      ` onclick="window.mapInterop.requestPlaceDetails('${safeId}'); return false;">${label}</button>` +
      `</div>`
    );
  }

  return {
    init: function (containerId, dotnetRef, lat, lon, zoom) {
      dotNetRef = dotnetRef;
      ensureMap(containerId, lat, lon, zoom);
      setTimeout(function () {
        if (map) map.invalidateSize();
      }, 200);
    },

    dispose: function () {
      destroyMap();
      dotNetRef = null;
    },

    invalidateSize: function () {
      if (map) map.invalidateSize();
    },

    setBaseLayer: function (mode) {
      if (!map) return;
      if (mode === "sat" && activeBase !== "sat") {
        map.removeLayer(streetsLayer);
        map.addLayer(satLayer);
        map.addLayer(labelsLayer);
        activeBase = "sat";
      } else if (mode === "streets" && activeBase !== "streets") {
        map.removeLayer(satLayer);
        map.removeLayer(labelsLayer);
        map.addLayer(streetsLayer);
        activeBase = "streets";
      }
    },

    setMarkers: function (markers, detailsLabel) {
      if (!map || !markerLayer) return;
      markerLayer.clearLayers();
      markersById.clear();
      (markers || []).forEach(function (m) {
        const isSelected = !!m.isHighlighted;
        const placeId = String(m.id);
        const marker = L.marker([m.lat, m.lon], {
          icon: createMarkerIcon(m.color || "#607d8b", isSelected),
          title: m.name || "",
          zIndexOffset: isSelected ? 1000 : 0,
        });
        marker.bindPopup(formatPopup(placeId, m.name, m.rating, detailsLabel));
        bindPopupInteraction(marker);
        marker.on("click", function (ev) {
          if (L.DomEvent) {
            L.DomEvent.stopPropagation(ev);
          }
          if (dotNetRef) {
            dotNetRef.invokeMethodAsync("OnMarkerClicked", placeId);
          }
        });
        markerLayer.addLayer(marker);
        markersById.set(placeId, marker);
      });
    },

    fitToMarkers: function () {
      if (!map || !markerLayer) return;
      const layers = markerLayer.getLayers();
      if (layers.length === 0) return;
      if (layers.length === 1) {
        const latlng = layers[0].getLatLng();
        map.setView([latlng.lat, latlng.lng], Math.max(map.getZoom(), 12), { animate: false });
        return;
      }
      const group = L.featureGroup(layers);
      map.fitBounds(group.getBounds(), { padding: [40, 40], maxZoom: 14, animate: false });
    },

    focusPlace: function (id, zoom, lat, lon) {
      if (!map) return "no-map";
      const targetZoom = zoom || 14;
      const marker = markersById.get(String(id));
      if (marker) {
        map.setView(marker.getLatLng(), targetZoom, { animate: false });
        marker.openPopup();
        return "by-marker";
      }
      if (lat != null && lon != null) {
        map.setView([lat, lon], targetZoom, { animate: false });
        return "by-latlng";
      }
      return "not-found";
    },

    drawRoute: function (points, isFallback) {
      if (!map || !routeLayer) return;
      routeLayer.clearLayers();
      if (!points || points.length < 2) return;
      const latlngs = points.map(function (p) {
        return [p.lat, p.lon];
      });
      L.polyline(latlngs, {
        color: isFallback ? "#ffb74d" : "#7ddecf",
        weight: 5,
        opacity: 0.9,
      }).addTo(routeLayer);
      map.fitBounds(latlngs, { padding: [50, 50] });
    },

    fitToRoute: function () {
      if (!map || !routeLayer) return;
      const layers = routeLayer.getLayers();
      if (layers.length === 0) return;
      const group = L.featureGroup(layers);
      const bounds = group.getBounds();
      if (!bounds.isValid()) return;
      map.fitBounds(bounds, { padding: [50, 50] });
    },

    clearRoute: function () {
      if (routeLayer) routeLayer.clearLayers();
    },

    setPickPoint: function (lat, lon) {
      if (!map || !pickPointLayer) return;
      pickPointLayer.clearLayers();
      L.marker([lat, lon], {
        icon: createPickPointIcon(),
        interactive: false,
        zIndexOffset: 1000,
      }).addTo(pickPointLayer);
    },

    clearPickPoint: function () {
      if (pickPointLayer) pickPointLayer.clearLayers();
    },

    requestPlaceDetails: function (placeId) {
      requestPlaceDetails(placeId);
    },
  };
})();
