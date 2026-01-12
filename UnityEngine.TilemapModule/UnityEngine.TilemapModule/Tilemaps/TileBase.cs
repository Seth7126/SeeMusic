using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000005 RID: 5
	public class TileBase : ScriptableObject
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00002EA8 File Offset: 0x000010A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181817, XrefRangeEnd = 1181823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RefreshTile(Vector3Int position, ITilemap tilemap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tilemap);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TileBase.NativeMethodInfoPtr_RefreshTile_Public_Virtual_New_Void_Vector3Int_ITilemap_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002F20 File Offset: 0x00001120
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tilemap);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &tileData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TileBase.NativeMethodInfoPtr_GetTileData_Public_Virtual_New_Void_Vector3Int_ITilemap_byref_TileData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002FAC File Offset: 0x000011AC
		[CallerCount(0)]
		public unsafe TileData GetTileDataNoRef(Vector3Int position, ITilemap tilemap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tilemap);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileBase.NativeMethodInfoPtr_GetTileDataNoRef_Private_TileData_Vector3Int_ITilemap_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003028 File Offset: 0x00001228
		[CallerCount(71)]
		[CachedScanResults(RefRangeStart = 252147, RefRangeEnd = 252218, XrefRangeStart = 252147, XrefRangeEnd = 252218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool GetTileAnimationData(Vector3Int position, ITilemap tilemap, ref TileAnimationData tileAnimationData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tilemap);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(tileAnimationData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TileBase.NativeMethodInfoPtr_GetTileAnimationData_Public_Virtual_New_Boolean_Vector3Int_ITilemap_byref_TileAnimationData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000030C8 File Offset: 0x000012C8
		[CallerCount(0)]
		public unsafe TileAnimationData GetTileAnimationDataNoRef(Vector3Int position, ITilemap tilemap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tilemap);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileBase.NativeMethodInfoPtr_GetTileAnimationDataNoRef_Private_TileAnimationData_Vector3Int_ITilemap_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new TileAnimationData(intPtr);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003140 File Offset: 0x00001340
		[CallerCount(0)]
		public unsafe void GetTileAnimationDataRef(Vector3Int position, ITilemap tilemap, ref TileAnimationData tileAnimationData, ref bool hasAnimation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tilemap);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(tileAnimationData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hasAnimation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileBase.NativeMethodInfoPtr_GetTileAnimationDataRef_Private_Void_Vector3Int_ITilemap_byref_TileAnimationData_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000031DC File Offset: 0x000013DC
		[CallerCount(71)]
		[CachedScanResults(RefRangeStart = 252147, RefRangeEnd = 252218, XrefRangeStart = 252147, XrefRangeEnd = 252218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartUp(Vector3Int position, ITilemap tilemap, GameObject go)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tilemap);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TileBase.NativeMethodInfoPtr_StartUp_Public_Virtual_New_Boolean_Vector3Int_ITilemap_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000327C File Offset: 0x0000147C
		[CallerCount(0)]
		public unsafe void StartUpRef(Vector3Int position, ITilemap tilemap, GameObject go, ref bool startUpInvokedByUser)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tilemap);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &startUpInvokedByUser;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileBase.NativeMethodInfoPtr_StartUpRef_Private_Void_Vector3Int_ITilemap_GameObject_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003314 File Offset: 0x00001514
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54210, XrefRangeEnd = 54229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TileBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TileBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003360 File Offset: 0x00001560
		// Note: this type is marked as 'beforefieldinit'.
		static TileBase()
		{
			Il2CppClassPointerStore<TileBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TilemapModule.dll", "UnityEngine.Tilemaps", "TileBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TileBase>.NativeClassPtr);
			TileBase.NativeMethodInfoPtr_RefreshTile_Public_Virtual_New_Void_Vector3Int_ITilemap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileBase>.NativeClassPtr, 100663316);
			TileBase.NativeMethodInfoPtr_GetTileData_Public_Virtual_New_Void_Vector3Int_ITilemap_byref_TileData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileBase>.NativeClassPtr, 100663317);
			TileBase.NativeMethodInfoPtr_GetTileDataNoRef_Private_TileData_Vector3Int_ITilemap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileBase>.NativeClassPtr, 100663318);
			TileBase.NativeMethodInfoPtr_GetTileAnimationData_Public_Virtual_New_Boolean_Vector3Int_ITilemap_byref_TileAnimationData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileBase>.NativeClassPtr, 100663319);
			TileBase.NativeMethodInfoPtr_GetTileAnimationDataNoRef_Private_TileAnimationData_Vector3Int_ITilemap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileBase>.NativeClassPtr, 100663320);
			TileBase.NativeMethodInfoPtr_GetTileAnimationDataRef_Private_Void_Vector3Int_ITilemap_byref_TileAnimationData_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileBase>.NativeClassPtr, 100663321);
			TileBase.NativeMethodInfoPtr_StartUp_Public_Virtual_New_Boolean_Vector3Int_ITilemap_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileBase>.NativeClassPtr, 100663322);
			TileBase.NativeMethodInfoPtr_StartUpRef_Private_Void_Vector3Int_ITilemap_GameObject_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileBase>.NativeClassPtr, 100663323);
			TileBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileBase>.NativeClassPtr, 100663324);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003444 File Offset: 0x00001644
		public TileBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_RefreshTile_Public_Virtual_New_Void_Vector3Int_ITilemap_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_GetTileData_Public_Virtual_New_Void_Vector3Int_ITilemap_byref_TileData_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_GetTileDataNoRef_Private_TileData_Vector3Int_ITilemap_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_GetTileAnimationData_Public_Virtual_New_Boolean_Vector3Int_ITilemap_byref_TileAnimationData_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_GetTileAnimationDataNoRef_Private_TileAnimationData_Vector3Int_ITilemap_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_GetTileAnimationDataRef_Private_Void_Vector3Int_ITilemap_byref_TileAnimationData_byref_Boolean_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_StartUp_Public_Virtual_New_Boolean_Vector3Int_ITilemap_GameObject_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_StartUpRef_Private_Void_Vector3Int_ITilemap_GameObject_byref_Boolean_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
