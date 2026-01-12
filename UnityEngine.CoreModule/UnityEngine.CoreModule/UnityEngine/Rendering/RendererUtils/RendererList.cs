using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.RendererUtils
{
	// Token: 0x02000919 RID: 2329
	[StructLayout(2)]
	public struct RendererList
	{
		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x0600319E RID: 12702 RVA: 0x000A069C File Offset: 0x0009E89C
		public unsafe bool isValid
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 845203, RefRangeEnd = 845205, XrefRangeStart = 845198, XrefRangeEnd = 845203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererList.NativeMethodInfoPtr_get_isValid_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600319F RID: 12703 RVA: 0x000A06E0 File Offset: 0x0009E8E0
		[CallerCount(0)]
		public unsafe RendererList(UIntPtr ctx, uint indx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ctx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererList.NativeMethodInfoPtr__ctor_Internal_Void_UIntPtr_UInt32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031A0 RID: 12704 RVA: 0x000A0738 File Offset: 0x0009E938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845205, XrefRangeEnd = 845207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool get_isValid_Injected(ref RendererList _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererList.NativeMethodInfoPtr_get_isValid_Injected_Private_Static_Boolean_byref_RendererList_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060031A1 RID: 12705 RVA: 0x000A078C File Offset: 0x0009E98C
		// Note: this type is marked as 'beforefieldinit'.
		static RendererList()
		{
			Il2CppClassPointerStore<RendererList>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering.RendererUtils", "RendererList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RendererList>.NativeClassPtr);
			RendererList.NativeFieldInfoPtr_context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererList>.NativeClassPtr, "context");
			RendererList.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererList>.NativeClassPtr, "index");
			RendererList.NativeFieldInfoPtr_frame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererList>.NativeClassPtr, "frame");
			RendererList.NativeFieldInfoPtr_nullRendererList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererList>.NativeClassPtr, "nullRendererList");
			RendererList.NativeMethodInfoPtr_get_isValid_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererList>.NativeClassPtr, 100666967);
			RendererList.NativeMethodInfoPtr__ctor_Internal_Void_UIntPtr_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererList>.NativeClassPtr, 100666968);
			RendererList.NativeMethodInfoPtr_get_isValid_Injected_Private_Static_Boolean_byref_RendererList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererList>.NativeClassPtr, 100666970);
		}

		// Token: 0x060031A2 RID: 12706 RVA: 0x000A0848 File Offset: 0x0009EA48
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RendererList>.NativeClassPtr, ref this));
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060031A3 RID: 12707 RVA: 0x000A085C File Offset: 0x0009EA5C
		// (set) Token: 0x060031A4 RID: 12708 RVA: 0x000A087A File Offset: 0x0009EA7A
		public unsafe static RendererList nullRendererList
		{
			get
			{
				RendererList rendererList;
				IL2CPP.il2cpp_field_static_get_value(RendererList.NativeFieldInfoPtr_nullRendererList, (void*)(&rendererList));
				return rendererList;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererList.NativeFieldInfoPtr_nullRendererList, (void*)(&value));
			}
		}

		// Token: 0x04001F7B RID: 8059
		private static readonly IntPtr NativeFieldInfoPtr_context;

		// Token: 0x04001F7C RID: 8060
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x04001F7D RID: 8061
		private static readonly IntPtr NativeFieldInfoPtr_frame;

		// Token: 0x04001F7E RID: 8062
		private static readonly IntPtr NativeFieldInfoPtr_nullRendererList;

		// Token: 0x04001F7F RID: 8063
		private static readonly IntPtr NativeMethodInfoPtr_get_isValid_Public_get_Boolean_0;

		// Token: 0x04001F80 RID: 8064
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_UIntPtr_UInt32_0;

		// Token: 0x04001F81 RID: 8065
		private static readonly IntPtr NativeMethodInfoPtr_get_isValid_Injected_Private_Static_Boolean_byref_RendererList_0;

		// Token: 0x04001F82 RID: 8066
		[FieldOffset(0)]
		public UIntPtr context;

		// Token: 0x04001F83 RID: 8067
		[FieldOffset(8)]
		public uint index;

		// Token: 0x04001F84 RID: 8068
		[FieldOffset(12)]
		public uint frame;
	}
}
