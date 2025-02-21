/***************************************************************
 * This file is the entry point for the jsinterops.
 * 
 * 
 * 
 * 
 */

import { setupWindowEvents } from './mapEvents.js';

// Import all functions needed for JSInterop
import {
    intialMapLoad,
    getMapBounds,
    loadMapLocation,
    toggleClickToAddMarker
} from './mapIntegration.js';

import { setZoomThreshold } from './states.js';
import { getDistance } from './mapUtils.js';
import { togglePlotState, clearPlotting } from './mapControls.js';
import { addLines, hideLayer, showLayer } from './trailFunctions.js';

// Initialize window events
setupWindowEvents();

// Re-export all functions for JSInterop - no function definitions here
export {
    intialMapLoad,
    getMapBounds,
    addLines,
    setZoomThreshold,
    hideLayer,
    showLayer,
    loadMapLocation,
    toggleClickToAddMarker,
    getDistance,
    togglePlotState,
    clearPlotting
};