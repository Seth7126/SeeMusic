using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace MH.WaterCausticsModules
{
	// Token: 0x02000002 RID: 2
	public class AtOnce : MonoBehaviour
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public unsafe MeshRenderer render
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr_get_render_Internal_get_MeshRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshRenderer>(intPtr3) : null;
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020A8 File Offset: 0x000002A8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1162307, RefRangeEnd = 1162310, XrefRangeStart = 1162301, XrefRangeEnd = 1162307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void setRenderEnable(bool isOn)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isOn;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr_setRenderEnable_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020FC File Offset: 0x000002FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1162331, RefRangeEnd = 1162333, XrefRangeStart = 1162310, XrefRangeEnd = 1162331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AtOnce init(WaterCausticsEffect summoner, Material mat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(summoner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr_init_Private_AtOnce_WaterCausticsEffect_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AtOnce>(intPtr3) : null;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002184 File Offset: 0x00000384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162333, XrefRangeEnd = 1162334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021C8 File Offset: 0x000003C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162334, XrefRangeEnd = 1162337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000220C File Offset: 0x0000040C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162337, XrefRangeEnd = 1162346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002250 File Offset: 0x00000450
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1162378, RefRangeEnd = 1162380, XrefRangeStart = 1162346, XrefRangeEnd = 1162378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void updateTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr_updateTransform_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002294 File Offset: 0x00000494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162380, XrefRangeEnd = 1162389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022D8 File Offset: 0x000004D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162436, RefRangeEnd = 1162437, XrefRangeStart = 1162389, XrefRangeEnd = 1162436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Mesh getMesh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr_getMesh_Private_Mesh_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002330 File Offset: 0x00000530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162437, XrefRangeEnd = 1162449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AtOnce Create(WaterCausticsEffect summoner, Material mat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(summoner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr_Create_Internal_Static_AtOnce_WaterCausticsEffect_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AtOnce>(intPtr3) : null;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000023A8 File Offset: 0x000005A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162449, XrefRangeEnd = 1162456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnSummonerDestroyed(ref AtOnce a)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr_OnSummonerDestroyed_Internal_Static_Void_byref_AtOnce_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				a = ((intPtr4 == 0) ? null : new AtOnce(intPtr4));
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002414 File Offset: 0x00000614
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162461, RefRangeEnd = 1162462, XrefRangeStart = 1162456, XrefRangeEnd = 1162461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void destroy<T>(ref T o) where T : global::UnityEngine.Object
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(o);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AtOnce.MethodInfoStoreGeneric_destroy_Private_Static_Void_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				o = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002480 File Offset: 0x00000680
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1162472, RefRangeEnd = 1162477, XrefRangeStart = 1162462, XrefRangeEnd = 1162472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void destroy(global::UnityEngine.Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr_destroy_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000024CC File Offset: 0x000006CC
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AtOnce()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AtOnce>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtOnce.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002518 File Offset: 0x00000718
		// Note: this type is marked as 'beforefieldinit'.
		static AtOnce()
		{
			Il2CppClassPointerStore<AtOnce>.NativeClassPtr = IL2CPP.GetIl2CppClass("WaterCausticsModules.Effect.dll", "MH.WaterCausticsModules", "AtOnce");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AtOnce>.NativeClassPtr);
			AtOnce.NativeFieldInfoPtr__summoner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, "_summoner");
			AtOnce.NativeFieldInfoPtr__render = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, "_render");
			AtOnce.NativeFieldInfoPtr__inited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, "_inited");
			AtOnce.NativeFieldInfoPtr___mesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, "__mesh");
			AtOnce.NativeMethodInfoPtr_get_render_Internal_get_MeshRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663297);
			AtOnce.NativeMethodInfoPtr_setRenderEnable_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663298);
			AtOnce.NativeMethodInfoPtr_init_Private_AtOnce_WaterCausticsEffect_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663299);
			AtOnce.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663300);
			AtOnce.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663301);
			AtOnce.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663302);
			AtOnce.NativeMethodInfoPtr_updateTransform_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663303);
			AtOnce.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663304);
			AtOnce.NativeMethodInfoPtr_getMesh_Private_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663305);
			AtOnce.NativeMethodInfoPtr_Create_Internal_Static_AtOnce_WaterCausticsEffect_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663306);
			AtOnce.NativeMethodInfoPtr_OnSummonerDestroyed_Internal_Static_Void_byref_AtOnce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663307);
			AtOnce.NativeMethodInfoPtr_destroy_Private_Static_Void_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663308);
			AtOnce.NativeMethodInfoPtr_destroy_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663309);
			AtOnce.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtOnce>.NativeClassPtr, 100663310);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000026B0 File Offset: 0x000008B0
		public AtOnce(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000026BC File Offset: 0x000008BC
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000026F0 File Offset: 0x000008F0
		public unsafe WaterCausticsEffect _summoner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtOnce.NativeFieldInfoPtr__summoner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaterCausticsEffect>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtOnce.NativeFieldInfoPtr__summoner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002718 File Offset: 0x00000918
		// (set) Token: 0x06000014 RID: 20 RVA: 0x0000274C File Offset: 0x0000094C
		public unsafe MeshRenderer _render
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtOnce.NativeFieldInfoPtr__render);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtOnce.NativeFieldInfoPtr__render), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002774 File Offset: 0x00000974
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000279C File Offset: 0x0000099C
		public unsafe bool _inited
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtOnce.NativeFieldInfoPtr__inited);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtOnce.NativeFieldInfoPtr__inited)) = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000027C0 File Offset: 0x000009C0
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000027F4 File Offset: 0x000009F4
		public unsafe Mesh __mesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtOnce.NativeFieldInfoPtr___mesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtOnce.NativeFieldInfoPtr___mesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr__summoner;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr__render;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr__inited;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr___mesh;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_get_render_Internal_get_MeshRenderer_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_setRenderEnable_Private_Void_Boolean_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_init_Private_AtOnce_WaterCausticsEffect_Material_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_updateTransform_Private_Void_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_getMesh_Private_Mesh_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_AtOnce_WaterCausticsEffect_Material_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_OnSummonerDestroyed_Internal_Static_Void_byref_AtOnce_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_destroy_Private_Static_Void_byref_T_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_destroy_Private_Static_Void_Object_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000003 RID: 3
		private sealed class MethodInfoStoreGeneric_destroy_Private_Static_Void_byref_T_0<T>
		{
			// Token: 0x04000013 RID: 19
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AtOnce.NativeMethodInfoPtr_destroy_Private_Static_Void_byref_T_0, Il2CppClassPointerStore<AtOnce>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
