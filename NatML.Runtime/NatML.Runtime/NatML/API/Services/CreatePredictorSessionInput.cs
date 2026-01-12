using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using NatML.API.Types;

namespace NatML.API.Services
{
	// Token: 0x0200005D RID: 93
	public sealed class CreatePredictorSessionInput : Object
	{
		// Token: 0x0600045A RID: 1114 RVA: 0x00014EA0 File Offset: 0x000130A0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CreatePredictorSessionInput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CreatePredictorSessionInput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreatePredictorSessionInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00014EEC File Offset: 0x000130EC
		// Note: this type is marked as 'beforefieldinit'.
		static CreatePredictorSessionInput()
		{
			Il2CppClassPointerStore<CreatePredictorSessionInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "CreatePredictorSessionInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CreatePredictorSessionInput>.NativeClassPtr);
			CreatePredictorSessionInput.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreatePredictorSessionInput>.NativeClassPtr, "tag");
			CreatePredictorSessionInput.NativeFieldInfoPtr_format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreatePredictorSessionInput>.NativeClassPtr, "format");
			CreatePredictorSessionInput.NativeFieldInfoPtr_secret = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreatePredictorSessionInput>.NativeClassPtr, "secret");
			CreatePredictorSessionInput.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreatePredictorSessionInput>.NativeClassPtr, "client");
			CreatePredictorSessionInput.NativeFieldInfoPtr_device = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreatePredictorSessionInput>.NativeClassPtr, "device");
			CreatePredictorSessionInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreatePredictorSessionInput>.NativeClassPtr, 100663657);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00002833 File Offset: 0x00000A33
		public CreatePredictorSessionInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00014F94 File Offset: 0x00013194
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x00014FBD File Offset: 0x000131BD
		public unsafe string tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorSessionInput.NativeFieldInfoPtr_tag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorSessionInput.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00014FE4 File Offset: 0x000131E4
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x0001500C File Offset: 0x0001320C
		public unsafe GraphFormat format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorSessionInput.NativeFieldInfoPtr_format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorSessionInput.NativeFieldInfoPtr_format)) = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x00015030 File Offset: 0x00013230
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x00015059 File Offset: 0x00013259
		public unsafe string secret
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorSessionInput.NativeFieldInfoPtr_secret);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorSessionInput.NativeFieldInfoPtr_secret), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x00015080 File Offset: 0x00013280
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x000150A9 File Offset: 0x000132A9
		public unsafe string client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorSessionInput.NativeFieldInfoPtr_client);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorSessionInput.NativeFieldInfoPtr_client), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x000150D0 File Offset: 0x000132D0
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x000150F9 File Offset: 0x000132F9
		public unsafe string device
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorSessionInput.NativeFieldInfoPtr_device);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorSessionInput.NativeFieldInfoPtr_device), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeFieldInfoPtr_tag;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeFieldInfoPtr_format;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeFieldInfoPtr_secret;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeFieldInfoPtr_device;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
