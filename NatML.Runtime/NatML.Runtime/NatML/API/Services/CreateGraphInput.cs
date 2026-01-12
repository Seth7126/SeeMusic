using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using NatML.API.Types;

namespace NatML.API.Services
{
	// Token: 0x02000051 RID: 81
	public sealed class CreateGraphInput : Object
	{
		// Token: 0x060003E3 RID: 995 RVA: 0x00013158 File Offset: 0x00011358
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CreateGraphInput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CreateGraphInput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreateGraphInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x000131A4 File Offset: 0x000113A4
		// Note: this type is marked as 'beforefieldinit'.
		static CreateGraphInput()
		{
			Il2CppClassPointerStore<CreateGraphInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "CreateGraphInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CreateGraphInput>.NativeClassPtr);
			CreateGraphInput.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreateGraphInput>.NativeClassPtr, "tag");
			CreateGraphInput.NativeFieldInfoPtr_graph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreateGraphInput>.NativeClassPtr, "graph");
			CreateGraphInput.NativeFieldInfoPtr_format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreateGraphInput>.NativeClassPtr, "format");
			CreateGraphInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreateGraphInput>.NativeClassPtr, 100663635);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00002833 File Offset: 0x00000A33
		public CreateGraphInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x00013224 File Offset: 0x00011424
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x0001324D File Offset: 0x0001144D
		public unsafe string tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateGraphInput.NativeFieldInfoPtr_tag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateGraphInput.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00013274 File Offset: 0x00011474
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0001329D File Offset: 0x0001149D
		public unsafe string graph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateGraphInput.NativeFieldInfoPtr_graph);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateGraphInput.NativeFieldInfoPtr_graph), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x000132C4 File Offset: 0x000114C4
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x000132EC File Offset: 0x000114EC
		public unsafe GraphFormat format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateGraphInput.NativeFieldInfoPtr_format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateGraphInput.NativeFieldInfoPtr_format)) = value;
			}
		}

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeFieldInfoPtr_tag;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeFieldInfoPtr_graph;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeFieldInfoPtr_format;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
