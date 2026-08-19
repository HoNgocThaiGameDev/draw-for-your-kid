using UnityEngine;
using System.Collections.Generic;

///Auto-save drawing feature
///Saves and restores drawing strokes, stamps, and fill colors

namespace NebulaSoft.DrawingAndColoring.Logic
{
	public static class DrawingSaveManager
	{
		private const string SAVE_KEY_PREFIX = "DrawingSave_Shape_";
		private const string SAVE_COUNT_KEY = "DrawingSave_ShapeCount";

		#region Serializable Data Classes

		[System.Serializable]
		public class SavedShapeData
		{
			public List<SavedLineData> lines = new List<SavedLineData>();
			public List<SavedStampData> stamps = new List<SavedStampData>();
			public List<SavedPartColorData> partColors = new List<SavedPartColorData>();
			public int currentSortingOrder;
			public int lastPartSortingOrder;
		}

		[System.Serializable]
		public class SavedLineData
		{
			public float[] positionsX;
			public float[] positionsY;
			public float[] positionsZ;
			public float colorR, colorG, colorB, colorA;
			public float startWidth;
			public float endWidth;
			public int sortingOrder;
			public bool isActive;
			public int numCapVertices;
			public int textureMode; // LineTextureMode as int
			public int maskInteraction; // SpriteMaskInteraction as int
		}

		[System.Serializable]
		public class SavedStampData
		{
			public float posX, posY, posZ;
			public float rotX, rotY, rotZ;
			public string spriteName;
			public float colorR, colorG, colorB, colorA;
			public int sortingOrder;
			public bool isActive;
		}

		[System.Serializable]
		public class SavedPartColorData
		{
			public string partName;
			public float colorR, colorG, colorB, colorA;
			public int sortingOrder;
		}

		#endregion

		#region Save Methods

		/// <summary>
		/// Save all shapes' drawing data to PlayerPrefs.
		/// </summary>
		public static void SaveAllShapes()
		{
			if (Area.shapesDrawingContents == null || Area.shapesDrawingContents.Count == 0)
			{
				return;
			}

			int shapeCount = Area.shapesDrawingContents.Count;
			PlayerPrefs.SetInt(SAVE_COUNT_KEY, shapeCount);

			for (int i = 0; i < shapeCount; i++)
			{
				DrawingContents dc = Area.shapesDrawingContents[i];
				if (dc == null) continue;

				SavedShapeData shapeData = new SavedShapeData();
				shapeData.currentSortingOrder = dc.currentSortingOrder;
				shapeData.lastPartSortingOrder = dc.lastPartSortingOrder;

				// Save all child objects (lines and stamps)
				foreach (Transform child in dc.transform)
				{
					if (child == null) continue;

					LineRenderer lr = child.GetComponent<LineRenderer>();
					SpriteRenderer sr = child.GetComponent<SpriteRenderer>();

					if (lr != null)
					{
						// This is a line
						SavedLineData lineData = SaveLineRenderer(lr, child.gameObject.activeSelf);
						shapeData.lines.Add(lineData);
					}
					else if (sr != null && child.name == "Stamp")
					{
						// This is a stamp
						SavedStampData stampData = SaveStamp(sr, child);
						shapeData.stamps.Add(stampData);
					}
				}

				// Save part colors
				foreach (string key in dc.shapePartsColors.Keys)
				{
					SavedPartColorData partData = new SavedPartColorData();
					partData.partName = key;

					object colorObj = dc.shapePartsColors[key];
					if (colorObj is Color)
					{
						Color c = (Color)colorObj;
						partData.colorR = c.r;
						partData.colorG = c.g;
						partData.colorB = c.b;
						partData.colorA = c.a;
					}
					else if (colorObj is Gradient)
					{
						Gradient g = (Gradient)colorObj;
						if (g.colorKeys.Length > 0)
						{
							Color c = g.colorKeys[0].color;
							partData.colorR = c.r;
							partData.colorG = c.g;
							partData.colorB = c.b;
							partData.colorA = c.a;
						}
					}

					object sortObj = dc.shapePartsSortingOrder[key];
					if (sortObj != null)
					{
						partData.sortingOrder = (int)sortObj;
					}

					shapeData.partColors.Add(partData);
				}

				string json = JsonUtility.ToJson(shapeData);
				PlayerPrefs.SetString(SAVE_KEY_PREFIX + i, json);
			}

			PlayerPrefs.Save();
			Debug.Log("[DrawingSaveManager] Saved " + shapeCount + " shapes.");
		}

		private static SavedLineData SaveLineRenderer(LineRenderer lr, bool isActive)
		{
			SavedLineData data = new SavedLineData();
			data.isActive = isActive;

			int pointCount = lr.positionCount;
			data.positionsX = new float[pointCount];
			data.positionsY = new float[pointCount];
			data.positionsZ = new float[pointCount];

			Vector3[] positions = new Vector3[pointCount];
			lr.GetPositions(positions);

			for (int i = 0; i < pointCount; i++)
			{
				data.positionsX[i] = positions[i].x;
				data.positionsY[i] = positions[i].y;
				data.positionsZ[i] = positions[i].z;
			}

			// Save color (first color key from gradient)
			if (lr.colorGradient != null && lr.colorGradient.colorKeys.Length > 0)
			{
				Color c = lr.colorGradient.colorKeys[0].color;
				data.colorR = c.r;
				data.colorG = c.g;
				data.colorB = c.b;
				data.colorA = c.a;
			}

			data.startWidth = lr.startWidth;
			data.endWidth = lr.endWidth;
			data.sortingOrder = lr.sortingOrder;
			data.numCapVertices = lr.numCapVertices;
			data.textureMode = (int)lr.textureMode;
			data.maskInteraction = (int)lr.maskInteraction;

			return data;
		}

		private static SavedStampData SaveStamp(SpriteRenderer sr, Transform t)
		{
			SavedStampData data = new SavedStampData();
			data.posX = t.position.x;
			data.posY = t.position.y;
			data.posZ = t.position.z;
			data.rotX = t.rotation.eulerAngles.x;
			data.rotY = t.rotation.eulerAngles.y;
			data.rotZ = t.rotation.eulerAngles.z;
			data.spriteName = sr.sprite != null ? sr.sprite.name : "";
			data.colorR = sr.color.r;
			data.colorG = sr.color.g;
			data.colorB = sr.color.b;
			data.colorA = sr.color.a;
			data.sortingOrder = sr.sortingOrder;
			data.isActive = t.gameObject.activeSelf;
			return data;
		}

		#endregion

		#region Load Methods

		/// <summary>
		/// Load all shapes' drawing data from PlayerPrefs and restore them.
		/// </summary>
		/// <param name="linePrefab">The line prefab to instantiate for restored lines.</param>
		/// <param name="stampPrefab">The stamp prefab to instantiate for restored stamps.</param>
		public static void LoadAllShapes(GameObject linePrefab, GameObject stampPrefab)
		{
			if (!PlayerPrefs.HasKey(SAVE_COUNT_KEY))
			{
				return;
			}

			int shapeCount = PlayerPrefs.GetInt(SAVE_COUNT_KEY);

			if (Area.shapesDrawingContents == null || Area.shapesDrawingContents.Count == 0)
			{
				return;
			}

			for (int i = 0; i < shapeCount && i < Area.shapesDrawingContents.Count; i++)
			{
				string key = SAVE_KEY_PREFIX + i;
				if (!PlayerPrefs.HasKey(key)) continue;

				string json = PlayerPrefs.GetString(key);
				SavedShapeData shapeData = JsonUtility.FromJson<SavedShapeData>(json);

				if (shapeData == null) continue;

				DrawingContents dc = Area.shapesDrawingContents[i];
				if (dc == null) continue;

				// Restore sorting orders
				dc.currentSortingOrder = shapeData.currentSortingOrder;
				dc.lastPartSortingOrder = shapeData.lastPartSortingOrder;

				// Restore lines
				foreach (SavedLineData lineData in shapeData.lines)
				{
					RestoreLine(lineData, dc.transform, linePrefab, dc);
				}

				// Restore stamps
				foreach (SavedStampData stampData in shapeData.stamps)
				{
					RestoreStamp(stampData, dc.transform, stampPrefab, dc);
				}

				// Restore part colors
				foreach (SavedPartColorData partData in shapeData.partColors)
				{
					Color savedColor = new Color(partData.colorR, partData.colorG, partData.colorB, partData.colorA);

					// Update the DrawingContents hashtable
					if (dc.shapePartsColors.ContainsKey(partData.partName))
					{
						dc.shapePartsColors[partData.partName] = savedColor;
					}

					if (dc.shapePartsSortingOrder.ContainsKey(partData.partName))
					{
						dc.shapePartsSortingOrder[partData.partName] = partData.sortingOrder;
					}

					// Let ShapePart.Start() read these values from dc.shapePartsColors 
					// and dc.shapePartsSortingOrder so it caches the correct initial values (0 and white)
					// instead of caching the saved values as the "initial" state.
				}
			}

			Debug.Log("[DrawingSaveManager] Loaded drawing data for " + shapeCount + " shapes.");
		}

		private static void RestoreLine(SavedLineData data, Transform parent, GameObject linePrefab, DrawingContents dc)
		{
			if (data.positionsX == null || data.positionsX.Length == 0) return;

			GameObject lineObj = Object.Instantiate(linePrefab, Vector3.zero, Quaternion.identity);
			lineObj.name = "Line";
			lineObj.transform.SetParent(parent);

			// Remove the Line component since we're restoring a finished line
			Line lineComp = lineObj.GetComponent<Line>();
			if (lineComp != null)
			{
				Object.Destroy(lineComp);
			}

			LineRenderer lr = lineObj.GetComponent<LineRenderer>();
			if (lr == null)
			{
				lr = lineObj.AddComponent<LineRenderer>();
			}

			// Restore positions
			int pointCount = data.positionsX.Length;
			Vector3[] positions = new Vector3[pointCount];
			for (int i = 0; i < pointCount; i++)
			{
				positions[i] = new Vector3(data.positionsX[i], data.positionsY[i], data.positionsZ[i]);
			}

			lr.positionCount = pointCount;
			lr.SetPositions(positions);

			// Restore width
			lr.startWidth = data.startWidth;
			lr.endWidth = data.endWidth;

			// Restore color
			Color lineColor = new Color(data.colorR, data.colorG, data.colorB, data.colorA);
			Gradient gradient = new Gradient();
			gradient.SetKeys(
				new GradientColorKey[] { new GradientColorKey(lineColor, 0f), new GradientColorKey(lineColor, 1f) },
				new GradientAlphaKey[] { new GradientAlphaKey(lineColor.a, 0f), new GradientAlphaKey(lineColor.a, 1f) }
			);
			lr.colorGradient = gradient;

			// Restore sorting order
			lr.sortingOrder = data.sortingOrder;

			// Restore other properties
			lr.numCapVertices = data.numCapVertices;
			lr.textureMode = (LineTextureMode)data.textureMode;
			lr.maskInteraction = (SpriteMaskInteraction)data.maskInteraction;

			// Restore material (use default sprite material)
			lr.material = new Material(Shader.Find("Sprites/Default"));

			// Set active state
			lineObj.SetActive(data.isActive);

			// Add to history
			History history = dc.GetComponent<History>();
			if (history != null)
			{
				History.Element element = new History.Element();
				element.transform = lineObj.transform;
				element.type = History.Element.EType.Object;
				element.sortingOrder = data.sortingOrder;
				history.AddToPool(element);
			}
		}

		private static void RestoreStamp(SavedStampData data, Transform parent, GameObject stampPrefab, DrawingContents dc)
		{
			GameObject stampObj = Object.Instantiate(stampPrefab, Vector3.zero, Quaternion.identity);
			stampObj.name = "Stamp";
			stampObj.transform.SetParent(parent);
			stampObj.transform.position = new Vector3(data.posX, data.posY, data.posZ);
			stampObj.transform.rotation = Quaternion.Euler(data.rotX, data.rotY, data.rotZ);

			SpriteRenderer sr = stampObj.GetComponent<SpriteRenderer>();
			if (sr != null)
			{
				// Try to find the sprite by name from loaded resources
				if (!string.IsNullOrEmpty(data.spriteName))
				{
					Sprite[] allSprites = Resources.FindObjectsOfTypeAll<Sprite>();
					foreach (Sprite s in allSprites)
					{
						if (s.name == data.spriteName)
						{
							sr.sprite = s;
							break;
						}
					}
				}

				sr.color = new Color(data.colorR, data.colorG, data.colorB, data.colorA);
				sr.sortingOrder = data.sortingOrder;
			}

			stampObj.SetActive(data.isActive);

			// Add to history
			History history = dc.GetComponent<History>();
			if (history != null)
			{
				History.Element element = new History.Element();
				element.transform = stampObj.transform;
				element.type = History.Element.EType.Object;
				element.sortingOrder = data.sortingOrder;
				history.AddToPool(element);
			}
		}

		#endregion

		#region Clear Methods

		/// <summary>
		/// Clear saved data for a specific shape.
		/// </summary>
		/// <param name="shapeIndex">Index of the shape to clear.</param>
		public static void ClearShapeSave(int shapeIndex)
		{
			string key = SAVE_KEY_PREFIX + shapeIndex;
			if (PlayerPrefs.HasKey(key))
			{
				PlayerPrefs.DeleteKey(key);
				PlayerPrefs.Save();
			}
			Debug.Log("[DrawingSaveManager] Cleared save for shape " + shapeIndex);
		}

		/// <summary>
		/// Clear all saved drawing data.
		/// </summary>
		public static void ClearAllSaves()
		{
			if (PlayerPrefs.HasKey(SAVE_COUNT_KEY))
			{
				int count = PlayerPrefs.GetInt(SAVE_COUNT_KEY);
				for (int i = 0; i < count; i++)
				{
					PlayerPrefs.DeleteKey(SAVE_KEY_PREFIX + i);
				}
				PlayerPrefs.DeleteKey(SAVE_COUNT_KEY);
				PlayerPrefs.Save();
			}
			Debug.Log("[DrawingSaveManager] Cleared all saved drawing data.");
		}

		#endregion
	}
}
