using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.UI.Collections;

namespace UnityEngine.UI
{
	// Token: 0x0200000A RID: 10
	public class ClipperRegistry : Object
	{
		// Token: 0x06000087 RID: 135 RVA: 0x00004754 File Offset: 0x00002954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988029, XrefRangeEnd = 988038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClipperRegistry()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClipperRegistry>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperRegistry.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000088 RID: 136 RVA: 0x000047A0 File Offset: 0x000029A0
		public unsafe static ClipperRegistry instance
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 988053, RefRangeEnd = 988057, XrefRangeStart = 988038, XrefRangeEnd = 988053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperRegistry.NativeMethodInfoPtr_get_instance_Public_Static_get_ClipperRegistry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ClipperRegistry>(intPtr3) : null;
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000047E8 File Offset: 0x000029E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988057, XrefRangeEnd = 988064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cull()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperRegistry.NativeMethodInfoPtr_Cull_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000482C File Offset: 0x00002A2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 988068, RefRangeEnd = 988069, XrefRangeStart = 988064, XrefRangeEnd = 988068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Register(IClipper c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperRegistry.NativeMethodInfoPtr_Register_Public_Static_Void_IClipper_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004878 File Offset: 0x00002A78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 988074, RefRangeEnd = 988075, XrefRangeStart = 988069, XrefRangeEnd = 988074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Unregister(IClipper c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperRegistry.NativeMethodInfoPtr_Unregister_Public_Static_Void_IClipper_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000048C4 File Offset: 0x00002AC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 988080, RefRangeEnd = 988081, XrefRangeStart = 988075, XrefRangeEnd = 988080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Disable(IClipper c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperRegistry.NativeMethodInfoPtr_Disable_Public_Static_Void_IClipper_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004910 File Offset: 0x00002B10
		// Note: this type is marked as 'beforefieldinit'.
		static ClipperRegistry()
		{
			Il2CppClassPointerStore<ClipperRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "ClipperRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClipperRegistry>.NativeClassPtr);
			ClipperRegistry.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperRegistry>.NativeClassPtr, "s_Instance");
			ClipperRegistry.NativeFieldInfoPtr_m_Clippers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperRegistry>.NativeClassPtr, "m_Clippers");
			ClipperRegistry.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperRegistry>.NativeClassPtr, 100663369);
			ClipperRegistry.NativeMethodInfoPtr_get_instance_Public_Static_get_ClipperRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperRegistry>.NativeClassPtr, 100663370);
			ClipperRegistry.NativeMethodInfoPtr_Cull_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperRegistry>.NativeClassPtr, 100663371);
			ClipperRegistry.NativeMethodInfoPtr_Register_Public_Static_Void_IClipper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperRegistry>.NativeClassPtr, 100663372);
			ClipperRegistry.NativeMethodInfoPtr_Unregister_Public_Static_Void_IClipper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperRegistry>.NativeClassPtr, 100663373);
			ClipperRegistry.NativeMethodInfoPtr_Disable_Public_Static_Void_IClipper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperRegistry>.NativeClassPtr, 100663374);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000025B8 File Offset: 0x000007B8
		public ClipperRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008F RID: 143 RVA: 0x000049E0 File Offset: 0x00002BE0
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00004A0B File Offset: 0x00002C0B
		public unsafe static ClipperRegistry s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ClipperRegistry.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClipperRegistry>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ClipperRegistry.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004A20 File Offset: 0x00002C20
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00004A54 File Offset: 0x00002C54
		public unsafe IndexedSet<IClipper> m_Clippers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperRegistry.NativeFieldInfoPtr_m_Clippers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IndexedSet<IClipper>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperRegistry.NativeFieldInfoPtr_m_Clippers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr_m_Clippers;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_ClipperRegistry_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_Cull_Public_Void_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Static_Void_IClipper_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Public_Static_Void_IClipper_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_Disable_Public_Static_Void_IClipper_0;
	}
}
