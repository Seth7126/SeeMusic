using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Unity.Collections;
using UnityEngine.Rendering;

namespace UnityEngine.U2D
{
	// Token: 0x02000685 RID: 1669
	public static class SpriteDataAccessExtensions : Object
	{
		// Token: 0x060022E8 RID: 8936 RVA: 0x000704A8 File Offset: 0x0006E6A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836495, XrefRangeEnd = 836526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckAttributeTypeMatchesAndThrow<T>(UnityEngine.Rendering.VertexAttribute channel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteDataAccessExtensions.MethodInfoStoreGeneric_CheckAttributeTypeMatchesAndThrow_Private_Static_Void_VertexAttribute_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x000704F0 File Offset: 0x0006E6F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 836531, RefRangeEnd = 836533, XrefRangeStart = 836526, XrefRangeEnd = 836531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Unity.Collections.NativeSlice<T> GetVertexAttribute<T>(this Sprite sprite, UnityEngine.Rendering.VertexAttribute channel) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteDataAccessExtensions.MethodInfoStoreGeneric_GetVertexAttribute_Public_Static_NativeSlice_1_T_Sprite_VertexAttribute_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Unity.Collections.NativeSlice<T>(intPtr);
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x00070558 File Offset: 0x0006E758
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 836539, RefRangeEnd = 836540, XrefRangeStart = 836533, XrefRangeEnd = 836539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Unity.Collections.NativeArray<ushort> GetIndices(this Sprite sprite)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteDataAccessExtensions.NativeMethodInfoPtr_GetIndices_Public_Static_NativeArray_1_UInt16_Sprite_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Unity.Collections.NativeArray<ushort>(intPtr);
			}
		}

		// Token: 0x060022EB RID: 8939 RVA: 0x000705AC File Offset: 0x0006E7AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836540, XrefRangeEnd = 836542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SpriteChannelInfo GetIndicesInfo(Sprite sprite)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteDataAccessExtensions.NativeMethodInfoPtr_GetIndicesInfo_Private_Static_SpriteChannelInfo_Sprite_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x00070604 File Offset: 0x0006E804
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 836544, RefRangeEnd = 836545, XrefRangeStart = 836542, XrefRangeEnd = 836544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SpriteChannelInfo GetChannelInfo(Sprite sprite, UnityEngine.Rendering.VertexAttribute channel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteDataAccessExtensions.NativeMethodInfoPtr_GetChannelInfo_Private_Static_SpriteChannelInfo_Sprite_VertexAttribute_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x00070670 File Offset: 0x0006E870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836545, XrefRangeEnd = 836547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetIndicesInfo_Injected(Sprite sprite, out SpriteChannelInfo ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteDataAccessExtensions.NativeMethodInfoPtr_GetIndicesInfo_Injected_Private_Static_Void_Sprite_byref_SpriteChannelInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x000706D0 File Offset: 0x0006E8D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836547, XrefRangeEnd = 836549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetChannelInfo_Injected(Sprite sprite, UnityEngine.Rendering.VertexAttribute channel, out SpriteChannelInfo ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteDataAccessExtensions.NativeMethodInfoPtr_GetChannelInfo_Injected_Private_Static_Void_Sprite_VertexAttribute_byref_SpriteChannelInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x00070744 File Offset: 0x0006E944
		// Note: this type is marked as 'beforefieldinit'.
		static SpriteDataAccessExtensions()
		{
			Il2CppClassPointerStore<SpriteDataAccessExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.U2D", "SpriteDataAccessExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpriteDataAccessExtensions>.NativeClassPtr);
			SpriteDataAccessExtensions.NativeMethodInfoPtr_CheckAttributeTypeMatchesAndThrow_Private_Static_Void_VertexAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteDataAccessExtensions>.NativeClassPtr, 100665938);
			SpriteDataAccessExtensions.NativeMethodInfoPtr_GetVertexAttribute_Public_Static_NativeSlice_1_T_Sprite_VertexAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteDataAccessExtensions>.NativeClassPtr, 100665939);
			SpriteDataAccessExtensions.NativeMethodInfoPtr_GetIndices_Public_Static_NativeArray_1_UInt16_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteDataAccessExtensions>.NativeClassPtr, 100665940);
			SpriteDataAccessExtensions.NativeMethodInfoPtr_GetIndicesInfo_Private_Static_SpriteChannelInfo_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteDataAccessExtensions>.NativeClassPtr, 100665941);
			SpriteDataAccessExtensions.NativeMethodInfoPtr_GetChannelInfo_Private_Static_SpriteChannelInfo_Sprite_VertexAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteDataAccessExtensions>.NativeClassPtr, 100665942);
			SpriteDataAccessExtensions.NativeMethodInfoPtr_GetIndicesInfo_Injected_Private_Static_Void_Sprite_byref_SpriteChannelInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteDataAccessExtensions>.NativeClassPtr, 100665943);
			SpriteDataAccessExtensions.NativeMethodInfoPtr_GetChannelInfo_Injected_Private_Static_Void_Sprite_VertexAttribute_byref_SpriteChannelInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteDataAccessExtensions>.NativeClassPtr, 100665944);
			SpriteDataAccessExtensions.HasVertexAttributeDelegateField = IL2CPP.ResolveICall<SpriteDataAccessExtensions.HasVertexAttributeDelegate>("UnityEngine.U2D.SpriteDataAccessExtensions::HasVertexAttribute");
			SpriteDataAccessExtensions.SetVertexCountDelegateField = IL2CPP.ResolveICall<SpriteDataAccessExtensions.SetVertexCountDelegate>("UnityEngine.U2D.SpriteDataAccessExtensions::SetVertexCount");
			SpriteDataAccessExtensions.GetVertexCountDelegateField = IL2CPP.ResolveICall<SpriteDataAccessExtensions.GetVertexCountDelegate>("UnityEngine.U2D.SpriteDataAccessExtensions::GetVertexCount");
			SpriteDataAccessExtensions.SetBindPoseDataDelegateField = IL2CPP.ResolveICall<SpriteDataAccessExtensions.SetBindPoseDataDelegate>("UnityEngine.U2D.SpriteDataAccessExtensions::SetBindPoseData");
			SpriteDataAccessExtensions.SetIndicesDataDelegateField = IL2CPP.ResolveICall<SpriteDataAccessExtensions.SetIndicesDataDelegate>("UnityEngine.U2D.SpriteDataAccessExtensions::SetIndicesData");
			SpriteDataAccessExtensions.SetChannelDataDelegateField = IL2CPP.ResolveICall<SpriteDataAccessExtensions.SetChannelDataDelegate>("UnityEngine.U2D.SpriteDataAccessExtensions::SetChannelData");
			SpriteDataAccessExtensions.GetBoneInfoDelegateField = IL2CPP.ResolveICall<SpriteDataAccessExtensions.GetBoneInfoDelegate>("UnityEngine.U2D.SpriteDataAccessExtensions::GetBoneInfo");
			SpriteDataAccessExtensions.SetBoneDataDelegateField = IL2CPP.ResolveICall<SpriteDataAccessExtensions.SetBoneDataDelegate>("UnityEngine.U2D.SpriteDataAccessExtensions::SetBoneData");
			SpriteDataAccessExtensions.GetPrimaryVertexStreamSizeDelegateField = IL2CPP.ResolveICall<SpriteDataAccessExtensions.GetPrimaryVertexStreamSizeDelegate>("UnityEngine.U2D.SpriteDataAccessExtensions::GetPrimaryVertexStreamSize");
			SpriteDataAccessExtensions.GetBindPoseInfo_InjectedDelegateField = IL2CPP.ResolveICall<SpriteDataAccessExtensions.GetBindPoseInfo_InjectedDelegate>("UnityEngine.U2D.SpriteDataAccessExtensions::GetBindPoseInfo_Injected");
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x000039F2 File Offset: 0x00001BF2
		public SpriteDataAccessExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x0000386C File Offset: 0x00001A6C
		public static Unity.Collections.NativeArray<Matrix4x4> GetBindPoses(Sprite sprite)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void SetBindPoses(Sprite sprite, Unity.Collections.NativeArray<Matrix4x4> src)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void SetIndices(Sprite sprite, Unity.Collections.NativeArray<ushort> src)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x00070898 File Offset: 0x0006EA98
		public static Il2CppReferenceArray<SpriteBone> GetBones(Sprite sprite)
		{
			return SpriteDataAccessExtensions.GetBoneInfo(sprite);
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x000708B0 File Offset: 0x0006EAB0
		public static void SetBones(Sprite sprite, Il2CppReferenceArray<SpriteBone> src)
		{
			SpriteDataAccessExtensions.SetBoneData(sprite, src);
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x000708BB File Offset: 0x0006EABB
		public static bool HasVertexAttribute(Sprite sprite, UnityEngine.Rendering.VertexAttribute channel)
		{
			return SpriteDataAccessExtensions.HasVertexAttributeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(sprite), channel);
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x000708D4 File Offset: 0x0006EAD4
		public static void SetVertexCount(Sprite sprite, int count)
		{
			SpriteDataAccessExtensions.SetVertexCountDelegateField(IL2CPP.Il2CppObjectBaseToPtr(sprite), count);
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x000708ED File Offset: 0x0006EAED
		public static int GetVertexCount(Sprite sprite)
		{
			return SpriteDataAccessExtensions.GetVertexCountDelegateField(IL2CPP.Il2CppObjectBaseToPtr(sprite));
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x00070904 File Offset: 0x0006EB04
		public static SpriteChannelInfo GetBindPoseInfo(Sprite sprite)
		{
			SpriteChannelInfo spriteChannelInfo;
			SpriteDataAccessExtensions.GetBindPoseInfo_Injected(sprite, out spriteChannelInfo);
			return spriteChannelInfo;
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x0007091A File Offset: 0x0006EB1A
		public unsafe static void SetBindPoseData(Sprite sprite, void* src, int count)
		{
			SpriteDataAccessExtensions.SetBindPoseDataDelegateField(IL2CPP.Il2CppObjectBaseToPtr(sprite), IL2CPP.Il2CppObjectBaseToPtr(src), count);
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x0007093C File Offset: 0x0006EB3C
		public unsafe static void SetIndicesData(Sprite sprite, void* src, int count)
		{
			SpriteDataAccessExtensions.SetIndicesDataDelegateField(IL2CPP.Il2CppObjectBaseToPtr(sprite), IL2CPP.Il2CppObjectBaseToPtr(src), count);
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x0007095E File Offset: 0x0006EB5E
		public unsafe static void SetChannelData(Sprite sprite, UnityEngine.Rendering.VertexAttribute channel, void* src)
		{
			SpriteDataAccessExtensions.SetChannelDataDelegateField(IL2CPP.Il2CppObjectBaseToPtr(sprite), channel, IL2CPP.Il2CppObjectBaseToPtr(src));
		}

		// Token: 0x060022FD RID: 8957 RVA: 0x00070980 File Offset: 0x0006EB80
		public static Il2CppReferenceArray<SpriteBone> GetBoneInfo(Sprite sprite)
		{
			IntPtr intPtr = SpriteDataAccessExtensions.GetBoneInfoDelegateField(IL2CPP.Il2CppObjectBaseToPtr(sprite));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SpriteBone>>(intPtr2) : null;
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x000709B8 File Offset: 0x0006EBB8
		public static void SetBoneData(Sprite sprite, Il2CppReferenceArray<SpriteBone> src)
		{
			SpriteDataAccessExtensions.SetBoneDataDelegateField(IL2CPP.Il2CppObjectBaseToPtr(sprite), IL2CPP.Il2CppObjectBaseToPtr(src));
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x000709D6 File Offset: 0x0006EBD6
		public static int GetPrimaryVertexStreamSize(Sprite sprite)
		{
			return SpriteDataAccessExtensions.GetPrimaryVertexStreamSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(sprite));
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x000709EB File Offset: 0x0006EBEB
		public static void GetBindPoseInfo_Injected(Sprite sprite, out SpriteChannelInfo ret)
		{
			SpriteDataAccessExtensions.GetBindPoseInfo_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(sprite), out ret);
		}

		// Token: 0x040015AB RID: 5547
		private static readonly IntPtr NativeMethodInfoPtr_CheckAttributeTypeMatchesAndThrow_Private_Static_Void_VertexAttribute_0;

		// Token: 0x040015AC RID: 5548
		private static readonly IntPtr NativeMethodInfoPtr_GetVertexAttribute_Public_Static_NativeSlice_1_T_Sprite_VertexAttribute_0;

		// Token: 0x040015AD RID: 5549
		private static readonly IntPtr NativeMethodInfoPtr_GetIndices_Public_Static_NativeArray_1_UInt16_Sprite_0;

		// Token: 0x040015AE RID: 5550
		private static readonly IntPtr NativeMethodInfoPtr_GetIndicesInfo_Private_Static_SpriteChannelInfo_Sprite_0;

		// Token: 0x040015AF RID: 5551
		private static readonly IntPtr NativeMethodInfoPtr_GetChannelInfo_Private_Static_SpriteChannelInfo_Sprite_VertexAttribute_0;

		// Token: 0x040015B0 RID: 5552
		private static readonly IntPtr NativeMethodInfoPtr_GetIndicesInfo_Injected_Private_Static_Void_Sprite_byref_SpriteChannelInfo_0;

		// Token: 0x040015B1 RID: 5553
		private static readonly IntPtr NativeMethodInfoPtr_GetChannelInfo_Injected_Private_Static_Void_Sprite_VertexAttribute_byref_SpriteChannelInfo_0;

		// Token: 0x040015B2 RID: 5554
		private static readonly SpriteDataAccessExtensions.HasVertexAttributeDelegate HasVertexAttributeDelegateField;

		// Token: 0x040015B3 RID: 5555
		private static readonly SpriteDataAccessExtensions.SetVertexCountDelegate SetVertexCountDelegateField;

		// Token: 0x040015B4 RID: 5556
		private static readonly SpriteDataAccessExtensions.GetVertexCountDelegate GetVertexCountDelegateField;

		// Token: 0x040015B5 RID: 5557
		private static readonly SpriteDataAccessExtensions.SetBindPoseDataDelegate SetBindPoseDataDelegateField;

		// Token: 0x040015B6 RID: 5558
		private static readonly SpriteDataAccessExtensions.SetIndicesDataDelegate SetIndicesDataDelegateField;

		// Token: 0x040015B7 RID: 5559
		private static readonly SpriteDataAccessExtensions.SetChannelDataDelegate SetChannelDataDelegateField;

		// Token: 0x040015B8 RID: 5560
		private static readonly SpriteDataAccessExtensions.GetBoneInfoDelegate GetBoneInfoDelegateField;

		// Token: 0x040015B9 RID: 5561
		private static readonly SpriteDataAccessExtensions.SetBoneDataDelegate SetBoneDataDelegateField;

		// Token: 0x040015BA RID: 5562
		private static readonly SpriteDataAccessExtensions.GetPrimaryVertexStreamSizeDelegate GetPrimaryVertexStreamSizeDelegateField;

		// Token: 0x040015BB RID: 5563
		private static readonly SpriteDataAccessExtensions.GetBindPoseInfo_InjectedDelegate GetBindPoseInfo_InjectedDelegateField;

		// Token: 0x02000686 RID: 1670
		private sealed class MethodInfoStoreGeneric_CheckAttributeTypeMatchesAndThrow_Private_Static_Void_VertexAttribute_0<T>
		{
			// Token: 0x040015BC RID: 5564
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(SpriteDataAccessExtensions.NativeMethodInfoPtr_CheckAttributeTypeMatchesAndThrow_Private_Static_Void_VertexAttribute_0, Il2CppClassPointerStore<SpriteDataAccessExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000687 RID: 1671
		private sealed class MethodInfoStoreGeneric_GetVertexAttribute_Public_Static_NativeSlice_1_T_Sprite_VertexAttribute_0<T>
		{
			// Token: 0x040015BD RID: 5565
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(SpriteDataAccessExtensions.NativeMethodInfoPtr_GetVertexAttribute_Public_Static_NativeSlice_1_T_Sprite_VertexAttribute_0, Il2CppClassPointerStore<SpriteDataAccessExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000688 RID: 1672
		// (Invoke) Token: 0x06002304 RID: 8964
		private delegate bool HasVertexAttributeDelegate(IntPtr sprite, UnityEngine.Rendering.VertexAttribute channel);

		// Token: 0x02000689 RID: 1673
		// (Invoke) Token: 0x06002306 RID: 8966
		private delegate void SetVertexCountDelegate(IntPtr sprite, int count);

		// Token: 0x0200068A RID: 1674
		// (Invoke) Token: 0x06002308 RID: 8968
		private delegate int GetVertexCountDelegate(IntPtr sprite);

		// Token: 0x0200068B RID: 1675
		// (Invoke) Token: 0x0600230A RID: 8970
		private delegate void SetBindPoseDataDelegate(IntPtr sprite, IntPtr src, int count);

		// Token: 0x0200068C RID: 1676
		// (Invoke) Token: 0x0600230C RID: 8972
		private delegate void SetIndicesDataDelegate(IntPtr sprite, IntPtr src, int count);

		// Token: 0x0200068D RID: 1677
		// (Invoke) Token: 0x0600230E RID: 8974
		private delegate void SetChannelDataDelegate(IntPtr sprite, UnityEngine.Rendering.VertexAttribute channel, IntPtr src);

		// Token: 0x0200068E RID: 1678
		// (Invoke) Token: 0x06002310 RID: 8976
		private delegate IntPtr GetBoneInfoDelegate(IntPtr sprite);

		// Token: 0x0200068F RID: 1679
		// (Invoke) Token: 0x06002312 RID: 8978
		private delegate void SetBoneDataDelegate(IntPtr sprite, IntPtr src);

		// Token: 0x02000690 RID: 1680
		// (Invoke) Token: 0x06002314 RID: 8980
		private delegate int GetPrimaryVertexStreamSizeDelegate(IntPtr sprite);

		// Token: 0x02000691 RID: 1681
		// (Invoke) Token: 0x06002316 RID: 8982
		private delegate void GetBindPoseInfo_InjectedDelegate(IntPtr sprite, [Out] IntPtr ret);
	}
}
