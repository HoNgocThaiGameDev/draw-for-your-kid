using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using NebulaSoft.DrawingAndColoring.Utility;


namespace NebulaSoft.DrawingAndColoring.Logic
{
	public class SceneStartup : MonoBehaviour
	{
			// Use this for initialization
			void Start ()
			{
					ShowAd ();
			}

			public void ShowAd ()
			{
					if (SceneManager.GetActiveScene().name == "Album") {
						AdsManager.instance.ShowAdvertisment (AdPackage.AdEvent.Event.ON_LOAD_ALBUM_SCENE);
					} else if (SceneManager.GetActiveScene().name == "Game") {
						AdsManager.instance.ShowAdvertisment (AdPackage.AdEvent.Event.ON_LOAD_GAME_SCENE);
					} 
			}
			
			void OnDestroy ()
			{
					AdsManager.instance.HideAdvertisment ();
			}
	}
}
