using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.AI
{
	// Token: 0x02000002 RID: 2
	public static class NavMesh : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184709, XrefRangeEnd = 1184711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_CallOnNavMeshPreUpdate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavMesh.NativeMethodInfoPtr_Internal_CallOnNavMeshPreUpdate_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002084 File Offset: 0x00000284
		// Note: this type is marked as 'beforefieldinit'.
		static NavMesh()
		{
			Il2CppClassPointerStore<NavMesh>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AIModule.dll", "UnityEngine.AI", "NavMesh");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NavMesh>.NativeClassPtr);
			NavMesh.NativeFieldInfoPtr_onPreUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavMesh>.NativeClassPtr, "onPreUpdate");
			NavMesh.NativeMethodInfoPtr_Internal_CallOnNavMeshPreUpdate_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavMesh>.NativeClassPtr, 100663297);
			NavMesh.SetLayerCostDelegateField = IL2CPP.ResolveICall<NavMesh.SetLayerCostDelegate>("UnityEngine.AI.NavMesh::SetLayerCost");
			NavMesh.GetLayerCostDelegateField = IL2CPP.ResolveICall<NavMesh.GetLayerCostDelegate>("UnityEngine.AI.NavMesh::GetLayerCost");
			NavMesh.GetNavMeshLayerFromNameDelegateField = IL2CPP.ResolveICall<NavMesh.GetNavMeshLayerFromNameDelegate>("UnityEngine.AI.NavMesh::GetNavMeshLayerFromName");
			NavMesh.SetAreaCostDelegateField = IL2CPP.ResolveICall<NavMesh.SetAreaCostDelegate>("UnityEngine.AI.NavMesh::SetAreaCost");
			NavMesh.GetAreaCostDelegateField = IL2CPP.ResolveICall<NavMesh.GetAreaCostDelegate>("UnityEngine.AI.NavMesh::GetAreaCost");
			NavMesh.GetAreaFromNameDelegateField = IL2CPP.ResolveICall<NavMesh.GetAreaFromNameDelegate>("UnityEngine.AI.NavMesh::GetAreaFromName");
			NavMesh.get_avoidancePredictionTimeDelegateField = IL2CPP.ResolveICall<NavMesh.get_avoidancePredictionTimeDelegate>("UnityEngine.AI.NavMesh::get_avoidancePredictionTime");
			NavMesh.set_avoidancePredictionTimeDelegateField = IL2CPP.ResolveICall<NavMesh.set_avoidancePredictionTimeDelegate>("UnityEngine.AI.NavMesh::set_avoidancePredictionTime");
			NavMesh.get_pathfindingIterationsPerFrameDelegateField = IL2CPP.ResolveICall<NavMesh.get_pathfindingIterationsPerFrameDelegate>("UnityEngine.AI.NavMesh::get_pathfindingIterationsPerFrame");
			NavMesh.set_pathfindingIterationsPerFrameDelegateField = IL2CPP.ResolveICall<NavMesh.set_pathfindingIterationsPerFrameDelegate>("UnityEngine.AI.NavMesh::set_pathfindingIterationsPerFrame");
			NavMesh.IsValidNavMeshDataHandleDelegateField = IL2CPP.ResolveICall<NavMesh.IsValidNavMeshDataHandleDelegate>("UnityEngine.AI.NavMesh::IsValidNavMeshDataHandle");
			NavMesh.IsValidLinkHandleDelegateField = IL2CPP.ResolveICall<NavMesh.IsValidLinkHandleDelegate>("UnityEngine.AI.NavMesh::IsValidLinkHandle");
			NavMesh.InternalGetOwnerDelegateField = IL2CPP.ResolveICall<NavMesh.InternalGetOwnerDelegate>("UnityEngine.AI.NavMesh::InternalGetOwner");
			NavMesh.InternalSetOwnerDelegateField = IL2CPP.ResolveICall<NavMesh.InternalSetOwnerDelegate>("UnityEngine.AI.NavMesh::InternalSetOwner");
			NavMesh.InternalGetLinkOwnerDelegateField = IL2CPP.ResolveICall<NavMesh.InternalGetLinkOwnerDelegate>("UnityEngine.AI.NavMesh::InternalGetLinkOwner");
			NavMesh.InternalSetLinkOwnerDelegateField = IL2CPP.ResolveICall<NavMesh.InternalSetLinkOwnerDelegate>("UnityEngine.AI.NavMesh::InternalSetLinkOwner");
			NavMesh.AddNavMeshDataInternalDelegateField = IL2CPP.ResolveICall<NavMesh.AddNavMeshDataInternalDelegate>("UnityEngine.AI.NavMesh::AddNavMeshDataInternal");
			NavMesh.RemoveNavMeshDataInternalDelegateField = IL2CPP.ResolveICall<NavMesh.RemoveNavMeshDataInternalDelegate>("UnityEngine.AI.NavMesh::RemoveNavMeshDataInternal");
			NavMesh.RemoveLinkInternalDelegateField = IL2CPP.ResolveICall<NavMesh.RemoveLinkInternalDelegate>("UnityEngine.AI.NavMesh::RemoveLinkInternal");
			NavMesh.RemoveSettingsDelegateField = IL2CPP.ResolveICall<NavMesh.RemoveSettingsDelegate>("UnityEngine.AI.NavMesh::RemoveSettings");
			NavMesh.GetSettingsCountDelegateField = IL2CPP.ResolveICall<NavMesh.GetSettingsCountDelegate>("UnityEngine.AI.NavMesh::GetSettingsCount");
			NavMesh.GetSettingsNameFromIDDelegateField = IL2CPP.ResolveICall<NavMesh.GetSettingsNameFromIDDelegate>("UnityEngine.AI.NavMesh::GetSettingsNameFromID");
			NavMesh.RemoveAllNavMeshDataDelegateField = IL2CPP.ResolveICall<NavMesh.RemoveAllNavMeshDataDelegate>("UnityEngine.AI.NavMesh::RemoveAllNavMeshData");
			NavMesh.Raycast_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.Raycast_InjectedDelegate>("UnityEngine.AI.NavMesh::Raycast_Injected");
			NavMesh.CalculatePathInternal_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.CalculatePathInternal_InjectedDelegate>("UnityEngine.AI.NavMesh::CalculatePathInternal_Injected");
			NavMesh.FindClosestEdge_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.FindClosestEdge_InjectedDelegate>("UnityEngine.AI.NavMesh::FindClosestEdge_Injected");
			NavMesh.SamplePosition_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.SamplePosition_InjectedDelegate>("UnityEngine.AI.NavMesh::SamplePosition_Injected");
			NavMesh.AddNavMeshDataTransformedInternal_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.AddNavMeshDataTransformedInternal_InjectedDelegate>("UnityEngine.AI.NavMesh::AddNavMeshDataTransformedInternal_Injected");
			NavMesh.AddLinkInternal_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.AddLinkInternal_InjectedDelegate>("UnityEngine.AI.NavMesh::AddLinkInternal_Injected");
			NavMesh.SamplePositionFilter_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.SamplePositionFilter_InjectedDelegate>("UnityEngine.AI.NavMesh::SamplePositionFilter_Injected");
			NavMesh.FindClosestEdgeFilter_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.FindClosestEdgeFilter_InjectedDelegate>("UnityEngine.AI.NavMesh::FindClosestEdgeFilter_Injected");
			NavMesh.RaycastFilter_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.RaycastFilter_InjectedDelegate>("UnityEngine.AI.NavMesh::RaycastFilter_Injected");
			NavMesh.CalculatePathFilterInternal_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.CalculatePathFilterInternal_InjectedDelegate>("UnityEngine.AI.NavMesh::CalculatePathFilterInternal_Injected");
			NavMesh.CreateSettings_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.CreateSettings_InjectedDelegate>("UnityEngine.AI.NavMesh::CreateSettings_Injected");
			NavMesh.GetSettingsByID_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.GetSettingsByID_InjectedDelegate>("UnityEngine.AI.NavMesh::GetSettingsByID_Injected");
			NavMesh.GetSettingsByIndex_InjectedDelegateField = IL2CPP.ResolveICall<NavMesh.GetSettingsByIndex_InjectedDelegate>("UnityEngine.AI.NavMesh::GetSettingsByIndex_Injected");
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000022F8 File Offset: 0x000004F8
		public NavMesh(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002304 File Offset: 0x00000504
		// (set) Token: 0x06000005 RID: 5 RVA: 0x0000232F File Offset: 0x0000052F
		public unsafe static NavMesh.OnNavMeshPreUpdate onPreUpdate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NavMesh.NativeFieldInfoPtr_onPreUpdate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NavMesh.OnNavMeshPreUpdate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NavMesh.NativeFieldInfoPtr_onPreUpdate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002344 File Offset: 0x00000544
		public static bool Raycast(Vector3 sourcePosition, Vector3 targetPosition, out NavMeshHit hit, int areaMask)
		{
			return NavMesh.Raycast_Injected(ref sourcePosition, ref targetPosition, out hit, areaMask);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002354 File Offset: 0x00000554
		public static bool CalculatePath(Vector3 sourcePosition, Vector3 targetPosition, int areaMask, NavMeshPath path)
		{
			path.ClearCorners();
			return NavMesh.CalculatePathInternal(sourcePosition, targetPosition, areaMask, path);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002376 File Offset: 0x00000576
		public static bool CalculatePathInternal(Vector3 sourcePosition, Vector3 targetPosition, int areaMask, NavMeshPath path)
		{
			return NavMesh.CalculatePathInternal_Injected(ref sourcePosition, ref targetPosition, areaMask, path);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002383 File Offset: 0x00000583
		public static bool FindClosestEdge(Vector3 sourcePosition, out NavMeshHit hit, int areaMask)
		{
			return NavMesh.FindClosestEdge_Injected(ref sourcePosition, out hit, areaMask);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000238E File Offset: 0x0000058E
		public static bool SamplePosition(Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask)
		{
			return NavMesh.SamplePosition_Injected(ref sourcePosition, out hit, maxDistance, areaMask);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000239A File Offset: 0x0000059A
		public static void SetLayerCost(int layer, float cost)
		{
			NavMesh.SetLayerCostDelegateField(layer, cost);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023AE File Offset: 0x000005AE
		public static float GetLayerCost(int layer)
		{
			return NavMesh.GetLayerCostDelegateField(layer);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000023BE File Offset: 0x000005BE
		public static int GetNavMeshLayerFromName(string layerName)
		{
			return NavMesh.GetNavMeshLayerFromNameDelegateField(IL2CPP.ManagedStringToIl2Cpp(layerName));
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000023D3 File Offset: 0x000005D3
		public static void SetAreaCost(int areaIndex, float cost)
		{
			NavMesh.SetAreaCostDelegateField(areaIndex, cost);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000023E7 File Offset: 0x000005E7
		public static float GetAreaCost(int areaIndex)
		{
			return NavMesh.GetAreaCostDelegateField(areaIndex);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000023F7 File Offset: 0x000005F7
		public static int GetAreaFromName(string areaName)
		{
			return NavMesh.GetAreaFromNameDelegateField(IL2CPP.ManagedStringToIl2Cpp(areaName));
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000240C File Offset: 0x0000060C
		public static void Triangulate(out Vector3 vertices, out int indices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002419 File Offset: 0x00000619
		public static void AddOffMeshLinks()
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002419 File Offset: 0x00000619
		public static void RestoreNavMesh()
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000014 RID: 20 RVA: 0x0000241C File Offset: 0x0000061C
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002428 File Offset: 0x00000628
		public static float avoidancePredictionTime
		{
			get
			{
				return NavMesh.get_avoidancePredictionTimeDelegateField();
			}
			set
			{
				NavMesh.set_avoidancePredictionTimeDelegateField(value);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002438 File Offset: 0x00000638
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002444 File Offset: 0x00000644
		public static int pathfindingIterationsPerFrame
		{
			get
			{
				return NavMesh.get_pathfindingIterationsPerFrameDelegateField();
			}
			set
			{
				NavMesh.set_pathfindingIterationsPerFrameDelegateField(value);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002454 File Offset: 0x00000654
		public static NavMeshDataInstance AddNavMeshData(NavMeshData navMeshData)
		{
			bool flag = navMeshData == null;
			if (flag)
			{
				throw new ArgumentNullException("navMeshData");
			}
			return new NavMeshDataInstance
			{
				id = NavMesh.AddNavMeshDataInternal(navMeshData)
			};
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002494 File Offset: 0x00000694
		public static NavMeshDataInstance AddNavMeshData(NavMeshData navMeshData, Vector3 position, Quaternion rotation)
		{
			bool flag = navMeshData == null;
			if (flag)
			{
				throw new ArgumentNullException("navMeshData");
			}
			return new NavMeshDataInstance
			{
				id = NavMesh.AddNavMeshDataTransformedInternal(navMeshData, position, rotation)
			};
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000024D5 File Offset: 0x000006D5
		public static void RemoveNavMeshData(NavMeshDataInstance handle)
		{
			NavMesh.RemoveNavMeshDataInternal(handle.id);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000024E5 File Offset: 0x000006E5
		public static bool IsValidNavMeshDataHandle(int handle)
		{
			return NavMesh.IsValidNavMeshDataHandleDelegateField(handle);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000024F5 File Offset: 0x000006F5
		public static bool IsValidLinkHandle(int handle)
		{
			return NavMesh.IsValidLinkHandleDelegateField(handle);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002508 File Offset: 0x00000708
		public static Object InternalGetOwner(int dataID)
		{
			IntPtr intPtr = NavMesh.InternalGetOwnerDelegateField(dataID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000253B File Offset: 0x0000073B
		public static bool InternalSetOwner(int dataID, int ownerID)
		{
			return NavMesh.InternalSetOwnerDelegateField(dataID, ownerID);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002550 File Offset: 0x00000750
		public static Object InternalGetLinkOwner(int linkID)
		{
			IntPtr intPtr = NavMesh.InternalGetLinkOwnerDelegateField(linkID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002583 File Offset: 0x00000783
		public static bool InternalSetLinkOwner(int linkID, int ownerID)
		{
			return NavMesh.InternalSetLinkOwnerDelegateField(linkID, ownerID);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002597 File Offset: 0x00000797
		public static int AddNavMeshDataInternal(NavMeshData navMeshData)
		{
			return NavMesh.AddNavMeshDataInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(navMeshData));
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000025AC File Offset: 0x000007AC
		public static int AddNavMeshDataTransformedInternal(NavMeshData navMeshData, Vector3 position, Quaternion rotation)
		{
			return NavMesh.AddNavMeshDataTransformedInternal_Injected(navMeshData, ref position, ref rotation);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000025B8 File Offset: 0x000007B8
		public static void RemoveNavMeshDataInternal(int handle)
		{
			NavMesh.RemoveNavMeshDataInternalDelegateField(handle);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000025C8 File Offset: 0x000007C8
		public static NavMeshLinkInstance AddLink(NavMeshLinkData link)
		{
			return new NavMeshLinkInstance
			{
				id = NavMesh.AddLinkInternal(link, Vector3.zero, Quaternion.identity)
			};
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000025FC File Offset: 0x000007FC
		public static NavMeshLinkInstance AddLink(NavMeshLinkData link, Vector3 position, Quaternion rotation)
		{
			return new NavMeshLinkInstance
			{
				id = NavMesh.AddLinkInternal(link, position, rotation)
			};
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002627 File Offset: 0x00000827
		public static void RemoveLink(NavMeshLinkInstance handle)
		{
			NavMesh.RemoveLinkInternal(handle.id);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002637 File Offset: 0x00000837
		public static int AddLinkInternal(NavMeshLinkData link, Vector3 position, Quaternion rotation)
		{
			return NavMesh.AddLinkInternal_Injected(ref link, ref position, ref rotation);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002644 File Offset: 0x00000844
		public static void RemoveLinkInternal(int handle)
		{
			NavMesh.RemoveLinkInternalDelegateField(handle);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002654 File Offset: 0x00000854
		public static bool SamplePositionFilter(Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int type, int mask)
		{
			return NavMesh.SamplePositionFilter_Injected(ref sourcePosition, out hit, maxDistance, type, mask);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002662 File Offset: 0x00000862
		public static bool FindClosestEdgeFilter(Vector3 sourcePosition, out NavMeshHit hit, int type, int mask)
		{
			return NavMesh.FindClosestEdgeFilter_Injected(ref sourcePosition, out hit, type, mask);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000266E File Offset: 0x0000086E
		public static bool RaycastFilter(Vector3 sourcePosition, Vector3 targetPosition, out NavMeshHit hit, int type, int mask)
		{
			return NavMesh.RaycastFilter_Injected(ref sourcePosition, ref targetPosition, out hit, type, mask);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000267D File Offset: 0x0000087D
		public static bool CalculatePathFilterInternal(Vector3 sourcePosition, Vector3 targetPosition, NavMeshPath path, int type, int mask, Il2CppStructArray<float> costs)
		{
			return NavMesh.CalculatePathFilterInternal_Injected(ref sourcePosition, ref targetPosition, path, type, mask, costs);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002690 File Offset: 0x00000890
		public static NavMeshBuildSettings CreateSettings()
		{
			NavMeshBuildSettings navMeshBuildSettings;
			NavMesh.CreateSettings_Injected(out navMeshBuildSettings);
			return navMeshBuildSettings;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000026A5 File Offset: 0x000008A5
		public static void RemoveSettings(int agentTypeID)
		{
			NavMesh.RemoveSettingsDelegateField(agentTypeID);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000026B8 File Offset: 0x000008B8
		public static NavMeshBuildSettings GetSettingsByID(int agentTypeID)
		{
			NavMeshBuildSettings navMeshBuildSettings;
			NavMesh.GetSettingsByID_Injected(agentTypeID, out navMeshBuildSettings);
			return navMeshBuildSettings;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000026CE File Offset: 0x000008CE
		public static int GetSettingsCount()
		{
			return NavMesh.GetSettingsCountDelegateField();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000026DC File Offset: 0x000008DC
		public static NavMeshBuildSettings GetSettingsByIndex(int index)
		{
			NavMeshBuildSettings navMeshBuildSettings;
			NavMesh.GetSettingsByIndex_Injected(index, out navMeshBuildSettings);
			return navMeshBuildSettings;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000026F4 File Offset: 0x000008F4
		public static string GetSettingsNameFromID(int agentTypeID)
		{
			IntPtr intPtr = NavMesh.GetSettingsNameFromIDDelegateField(agentTypeID);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000271C File Offset: 0x0000091C
		public static void RemoveAllNavMeshData()
		{
			NavMesh.RemoveAllNavMeshDataDelegateField();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002728 File Offset: 0x00000928
		public static bool Raycast_Injected(ref Vector3 sourcePosition, ref Vector3 targetPosition, out NavMeshHit hit, int areaMask)
		{
			return NavMesh.Raycast_InjectedDelegateField(ref sourcePosition, ref targetPosition, out hit, areaMask);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002744 File Offset: 0x00000944
		public static bool CalculatePathInternal_Injected(ref Vector3 sourcePosition, ref Vector3 targetPosition, int areaMask, NavMeshPath path)
		{
			return NavMesh.CalculatePathInternal_InjectedDelegateField(ref sourcePosition, ref targetPosition, areaMask, IL2CPP.Il2CppObjectBaseToPtr(path));
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002765 File Offset: 0x00000965
		public static bool FindClosestEdge_Injected(ref Vector3 sourcePosition, out NavMeshHit hit, int areaMask)
		{
			return NavMesh.FindClosestEdge_InjectedDelegateField(ref sourcePosition, out hit, areaMask);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000277D File Offset: 0x0000097D
		public static bool SamplePosition_Injected(ref Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask)
		{
			return NavMesh.SamplePosition_InjectedDelegateField(ref sourcePosition, out hit, maxDistance, areaMask);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002799 File Offset: 0x00000999
		public static int AddNavMeshDataTransformedInternal_Injected(NavMeshData navMeshData, ref Vector3 position, ref Quaternion rotation)
		{
			return NavMesh.AddNavMeshDataTransformedInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(navMeshData), ref position, ref rotation);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000027B6 File Offset: 0x000009B6
		public static int AddLinkInternal_Injected(ref NavMeshLinkData link, ref Vector3 position, ref Quaternion rotation)
		{
			return NavMesh.AddLinkInternal_InjectedDelegateField(ref link, ref position, ref rotation);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000027CE File Offset: 0x000009CE
		public static bool SamplePositionFilter_Injected(ref Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int type, int mask)
		{
			return NavMesh.SamplePositionFilter_InjectedDelegateField(ref sourcePosition, out hit, maxDistance, type, mask);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000027EE File Offset: 0x000009EE
		public static bool FindClosestEdgeFilter_Injected(ref Vector3 sourcePosition, out NavMeshHit hit, int type, int mask)
		{
			return NavMesh.FindClosestEdgeFilter_InjectedDelegateField(ref sourcePosition, out hit, type, mask);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000280A File Offset: 0x00000A0A
		public static bool RaycastFilter_Injected(ref Vector3 sourcePosition, ref Vector3 targetPosition, out NavMeshHit hit, int type, int mask)
		{
			return NavMesh.RaycastFilter_InjectedDelegateField(ref sourcePosition, ref targetPosition, out hit, type, mask);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0000282A File Offset: 0x00000A2A
		public static bool CalculatePathFilterInternal_Injected(ref Vector3 sourcePosition, ref Vector3 targetPosition, NavMeshPath path, int type, int mask, Il2CppStructArray<float> costs)
		{
			return NavMesh.CalculatePathFilterInternal_InjectedDelegateField(ref sourcePosition, ref targetPosition, IL2CPP.Il2CppObjectBaseToPtr(path), type, mask, IL2CPP.Il2CppObjectBaseToPtr(costs));
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002858 File Offset: 0x00000A58
		public static void CreateSettings_Injected(out NavMeshBuildSettings ret)
		{
			NavMesh.CreateSettings_InjectedDelegateField(out ret);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002868 File Offset: 0x00000A68
		public static void GetSettingsByID_Injected(int agentTypeID, out NavMeshBuildSettings ret)
		{
			NavMesh.GetSettingsByID_InjectedDelegateField(agentTypeID, out ret);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000287C File Offset: 0x00000A7C
		public static void GetSettingsByIndex_Injected(int index, out NavMeshBuildSettings ret)
		{
			NavMesh.GetSettingsByIndex_InjectedDelegateField(index, out ret);
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_onPreUpdate;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CallOnNavMeshPreUpdate_Private_Static_Void_0;

		// Token: 0x04000003 RID: 3
		private static readonly NavMesh.SetLayerCostDelegate SetLayerCostDelegateField;

		// Token: 0x04000004 RID: 4
		private static readonly NavMesh.GetLayerCostDelegate GetLayerCostDelegateField;

		// Token: 0x04000005 RID: 5
		private static readonly NavMesh.GetNavMeshLayerFromNameDelegate GetNavMeshLayerFromNameDelegateField;

		// Token: 0x04000006 RID: 6
		private static readonly NavMesh.SetAreaCostDelegate SetAreaCostDelegateField;

		// Token: 0x04000007 RID: 7
		private static readonly NavMesh.GetAreaCostDelegate GetAreaCostDelegateField;

		// Token: 0x04000008 RID: 8
		private static readonly NavMesh.GetAreaFromNameDelegate GetAreaFromNameDelegateField;

		// Token: 0x04000009 RID: 9
		private static readonly NavMesh.get_avoidancePredictionTimeDelegate get_avoidancePredictionTimeDelegateField;

		// Token: 0x0400000A RID: 10
		private static readonly NavMesh.set_avoidancePredictionTimeDelegate set_avoidancePredictionTimeDelegateField;

		// Token: 0x0400000B RID: 11
		private static readonly NavMesh.get_pathfindingIterationsPerFrameDelegate get_pathfindingIterationsPerFrameDelegateField;

		// Token: 0x0400000C RID: 12
		private static readonly NavMesh.set_pathfindingIterationsPerFrameDelegate set_pathfindingIterationsPerFrameDelegateField;

		// Token: 0x0400000D RID: 13
		private static readonly NavMesh.IsValidNavMeshDataHandleDelegate IsValidNavMeshDataHandleDelegateField;

		// Token: 0x0400000E RID: 14
		private static readonly NavMesh.IsValidLinkHandleDelegate IsValidLinkHandleDelegateField;

		// Token: 0x0400000F RID: 15
		private static readonly NavMesh.InternalGetOwnerDelegate InternalGetOwnerDelegateField;

		// Token: 0x04000010 RID: 16
		private static readonly NavMesh.InternalSetOwnerDelegate InternalSetOwnerDelegateField;

		// Token: 0x04000011 RID: 17
		private static readonly NavMesh.InternalGetLinkOwnerDelegate InternalGetLinkOwnerDelegateField;

		// Token: 0x04000012 RID: 18
		private static readonly NavMesh.InternalSetLinkOwnerDelegate InternalSetLinkOwnerDelegateField;

		// Token: 0x04000013 RID: 19
		private static readonly NavMesh.AddNavMeshDataInternalDelegate AddNavMeshDataInternalDelegateField;

		// Token: 0x04000014 RID: 20
		private static readonly NavMesh.RemoveNavMeshDataInternalDelegate RemoveNavMeshDataInternalDelegateField;

		// Token: 0x04000015 RID: 21
		private static readonly NavMesh.RemoveLinkInternalDelegate RemoveLinkInternalDelegateField;

		// Token: 0x04000016 RID: 22
		private static readonly NavMesh.RemoveSettingsDelegate RemoveSettingsDelegateField;

		// Token: 0x04000017 RID: 23
		private static readonly NavMesh.GetSettingsCountDelegate GetSettingsCountDelegateField;

		// Token: 0x04000018 RID: 24
		private static readonly NavMesh.GetSettingsNameFromIDDelegate GetSettingsNameFromIDDelegateField;

		// Token: 0x04000019 RID: 25
		private static readonly NavMesh.RemoveAllNavMeshDataDelegate RemoveAllNavMeshDataDelegateField;

		// Token: 0x0400001A RID: 26
		private static readonly NavMesh.Raycast_InjectedDelegate Raycast_InjectedDelegateField;

		// Token: 0x0400001B RID: 27
		private static readonly NavMesh.CalculatePathInternal_InjectedDelegate CalculatePathInternal_InjectedDelegateField;

		// Token: 0x0400001C RID: 28
		private static readonly NavMesh.FindClosestEdge_InjectedDelegate FindClosestEdge_InjectedDelegateField;

		// Token: 0x0400001D RID: 29
		private static readonly NavMesh.SamplePosition_InjectedDelegate SamplePosition_InjectedDelegateField;

		// Token: 0x0400001E RID: 30
		private static readonly NavMesh.AddNavMeshDataTransformedInternal_InjectedDelegate AddNavMeshDataTransformedInternal_InjectedDelegateField;

		// Token: 0x0400001F RID: 31
		private static readonly NavMesh.AddLinkInternal_InjectedDelegate AddLinkInternal_InjectedDelegateField;

		// Token: 0x04000020 RID: 32
		private static readonly NavMesh.SamplePositionFilter_InjectedDelegate SamplePositionFilter_InjectedDelegateField;

		// Token: 0x04000021 RID: 33
		private static readonly NavMesh.FindClosestEdgeFilter_InjectedDelegate FindClosestEdgeFilter_InjectedDelegateField;

		// Token: 0x04000022 RID: 34
		private static readonly NavMesh.RaycastFilter_InjectedDelegate RaycastFilter_InjectedDelegateField;

		// Token: 0x04000023 RID: 35
		private static readonly NavMesh.CalculatePathFilterInternal_InjectedDelegate CalculatePathFilterInternal_InjectedDelegateField;

		// Token: 0x04000024 RID: 36
		private static readonly NavMesh.CreateSettings_InjectedDelegate CreateSettings_InjectedDelegateField;

		// Token: 0x04000025 RID: 37
		private static readonly NavMesh.GetSettingsByID_InjectedDelegate GetSettingsByID_InjectedDelegateField;

		// Token: 0x04000026 RID: 38
		private static readonly NavMesh.GetSettingsByIndex_InjectedDelegate GetSettingsByIndex_InjectedDelegateField;

		// Token: 0x02000003 RID: 3
		public sealed class OnNavMeshPreUpdate : MulticastDelegate
		{
			// Token: 0x06000041 RID: 65 RVA: 0x00002890 File Offset: 0x00000A90
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnNavMeshPreUpdate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NavMesh.OnNavMeshPreUpdate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavMesh.OnNavMeshPreUpdate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000042 RID: 66 RVA: 0x00002908 File Offset: 0x00000B08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavMesh.OnNavMeshPreUpdate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000043 RID: 67 RVA: 0x0000294A File Offset: 0x00000B4A
			// Note: this type is marked as 'beforefieldinit'.
			static OnNavMeshPreUpdate()
			{
				Il2CppClassPointerStore<NavMesh.OnNavMeshPreUpdate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NavMesh>.NativeClassPtr, "OnNavMeshPreUpdate");
				NavMesh.OnNavMeshPreUpdate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavMesh.OnNavMeshPreUpdate>.NativeClassPtr, 100663298);
				NavMesh.OnNavMeshPreUpdate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavMesh.OnNavMeshPreUpdate>.NativeClassPtr, 100663299);
			}

			// Token: 0x06000044 RID: 68 RVA: 0x00002988 File Offset: 0x00000B88
			public OnNavMeshPreUpdate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000045 RID: 69 RVA: 0x00002991 File Offset: 0x00000B91
			public static implicit operator NavMesh.OnNavMeshPreUpdate(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<NavMesh.OnNavMeshPreUpdate>(A_0);
			}

			// Token: 0x06000046 RID: 70 RVA: 0x00002999 File Offset: 0x00000B99
			public static NavMesh.OnNavMeshPreUpdate operator +(NavMesh.OnNavMeshPreUpdate A_0, NavMesh.OnNavMeshPreUpdate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<NavMesh.OnNavMeshPreUpdate>();
			}

			// Token: 0x06000047 RID: 71 RVA: 0x000029A7 File Offset: 0x00000BA7
			public static NavMesh.OnNavMeshPreUpdate operator -(NavMesh.OnNavMeshPreUpdate A_0, NavMesh.OnNavMeshPreUpdate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<NavMesh.OnNavMeshPreUpdate>();
				}
				return delegate2;
			}

			// Token: 0x04000027 RID: 39
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000028 RID: 40
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
		}

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000049 RID: 73
		private delegate void SetLayerCostDelegate(int layer, float cost);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600004B RID: 75
		private delegate float GetLayerCostDelegate(int layer);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x0600004D RID: 77
		private delegate int GetNavMeshLayerFromNameDelegate(IntPtr layerName);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x0600004F RID: 79
		private delegate void SetAreaCostDelegate(int areaIndex, float cost);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000051 RID: 81
		private delegate float GetAreaCostDelegate(int areaIndex);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000053 RID: 83
		private delegate int GetAreaFromNameDelegate(IntPtr areaName);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000055 RID: 85
		private delegate float get_avoidancePredictionTimeDelegate();

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000057 RID: 87
		private delegate void set_avoidancePredictionTimeDelegate(float value);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000059 RID: 89
		private delegate int get_pathfindingIterationsPerFrameDelegate();

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x0600005B RID: 91
		private delegate void set_pathfindingIterationsPerFrameDelegate(int value);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x0600005D RID: 93
		private delegate bool IsValidNavMeshDataHandleDelegate(int handle);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x0600005F RID: 95
		private delegate bool IsValidLinkHandleDelegate(int handle);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x06000061 RID: 97
		private delegate IntPtr InternalGetOwnerDelegate(int dataID);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x06000063 RID: 99
		private delegate bool InternalSetOwnerDelegate(int dataID, int ownerID);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000065 RID: 101
		private delegate IntPtr InternalGetLinkOwnerDelegate(int linkID);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000067 RID: 103
		private delegate bool InternalSetLinkOwnerDelegate(int linkID, int ownerID);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000069 RID: 105
		private delegate int AddNavMeshDataInternalDelegate(IntPtr navMeshData);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x0600006B RID: 107
		private delegate void RemoveNavMeshDataInternalDelegate(int handle);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x0600006D RID: 109
		private delegate void RemoveLinkInternalDelegate(int handle);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x0600006F RID: 111
		private delegate void RemoveSettingsDelegate(int agentTypeID);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000071 RID: 113
		private delegate int GetSettingsCountDelegate();

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x06000073 RID: 115
		private delegate IntPtr GetSettingsNameFromIDDelegate(int agentTypeID);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x06000075 RID: 117
		private delegate void RemoveAllNavMeshDataDelegate();

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x06000077 RID: 119
		private delegate bool Raycast_InjectedDelegate(IntPtr sourcePosition, IntPtr targetPosition, [Out] IntPtr hit, int areaMask);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000079 RID: 121
		private delegate bool CalculatePathInternal_InjectedDelegate(IntPtr sourcePosition, IntPtr targetPosition, int areaMask, IntPtr path);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x0600007B RID: 123
		private delegate bool FindClosestEdge_InjectedDelegate(IntPtr sourcePosition, [Out] IntPtr hit, int areaMask);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x0600007D RID: 125
		private delegate bool SamplePosition_InjectedDelegate(IntPtr sourcePosition, [Out] IntPtr hit, float maxDistance, int areaMask);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x0600007F RID: 127
		private delegate int AddNavMeshDataTransformedInternal_InjectedDelegate(IntPtr navMeshData, IntPtr position, IntPtr rotation);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x06000081 RID: 129
		private delegate int AddLinkInternal_InjectedDelegate(IntPtr link, IntPtr position, IntPtr rotation);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x06000083 RID: 131
		private delegate bool SamplePositionFilter_InjectedDelegate(IntPtr sourcePosition, [Out] IntPtr hit, float maxDistance, int type, int mask);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x06000085 RID: 133
		private delegate bool FindClosestEdgeFilter_InjectedDelegate(IntPtr sourcePosition, [Out] IntPtr hit, int type, int mask);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x06000087 RID: 135
		private delegate bool RaycastFilter_InjectedDelegate(IntPtr sourcePosition, IntPtr targetPosition, [Out] IntPtr hit, int type, int mask);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x06000089 RID: 137
		private delegate bool CalculatePathFilterInternal_InjectedDelegate(IntPtr sourcePosition, IntPtr targetPosition, IntPtr path, int type, int mask, IntPtr costs);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x0600008B RID: 139
		private delegate void CreateSettings_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x0600008D RID: 141
		private delegate void GetSettingsByID_InjectedDelegate(int agentTypeID, [Out] IntPtr ret);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x0600008F RID: 143
		private delegate void GetSettingsByIndex_InjectedDelegate(int index, [Out] IntPtr ret);
	}
}
