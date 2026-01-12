using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using NatML.API.Types;

namespace NatML.API.Services
{
	// Token: 0x02000052 RID: 82
	public sealed class DeleteGraphInput : Object
	{
		// Token: 0x060003EC RID: 1004 RVA: 0x00013310 File Offset: 0x00011510
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DeleteGraphInput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeleteGraphInput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeleteGraphInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0001335C File Offset: 0x0001155C
		// Note: this type is marked as 'beforefieldinit'.
		static DeleteGraphInput()
		{
			Il2CppClassPointerStore<DeleteGraphInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "DeleteGraphInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeleteGraphInput>.NativeClassPtr);
			DeleteGraphInput.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeleteGraphInput>.NativeClassPtr, "tag");
			DeleteGraphInput.NativeFieldInfoPtr_graph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeleteGraphInput>.NativeClassPtr, "graph");
			DeleteGraphInput.NativeFieldInfoPtr_format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeleteGraphInput>.NativeClassPtr, "format");
			DeleteGraphInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeleteGraphInput>.NativeClassPtr, 100663636);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00002833 File Offset: 0x00000A33
		public DeleteGraphInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x000133DC File Offset: 0x000115DC
		// (set) Token: 0x060003F0 RID: 1008 RVA: 0x00013405 File Offset: 0x00011605
		public unsafe string tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeleteGraphInput.NativeFieldInfoPtr_tag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeleteGraphInput.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x0001342C File Offset: 0x0001162C
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00013455 File Offset: 0x00011655
		public unsafe string graph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeleteGraphInput.NativeFieldInfoPtr_graph);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeleteGraphInput.NativeFieldInfoPtr_graph), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0001347C File Offset: 0x0001167C
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x000134A4 File Offset: 0x000116A4
		public unsafe GraphFormat format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeleteGraphInput.NativeFieldInfoPtr_format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeleteGraphInput.NativeFieldInfoPtr_format)) = value;
			}
		}

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeFieldInfoPtr_tag;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeFieldInfoPtr_graph;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeFieldInfoPtr_format;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
