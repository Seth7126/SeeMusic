using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using NatML.API.Types;

namespace NatML.API.Services
{
	// Token: 0x02000058 RID: 88
	public sealed class UpdatePredictorInput : Object
	{
		// Token: 0x06000434 RID: 1076 RVA: 0x00014654 File Offset: 0x00012854
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UpdatePredictorInput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpdatePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x000146A0 File Offset: 0x000128A0
		// Note: this type is marked as 'beforefieldinit'.
		static UpdatePredictorInput()
		{
			Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "UpdatePredictorInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr);
			UpdatePredictorInput.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr, "tag");
			UpdatePredictorInput.NativeFieldInfoPtr_description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr, "description");
			UpdatePredictorInput.NativeFieldInfoPtr_access = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr, "access");
			UpdatePredictorInput.NativeFieldInfoPtr_license = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr, "license");
			UpdatePredictorInput.NativeFieldInfoPtr_topics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr, "topics");
			UpdatePredictorInput.NativeFieldInfoPtr_media = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr, "media");
			UpdatePredictorInput.NativeFieldInfoPtr_labels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr, "labels");
			UpdatePredictorInput.NativeFieldInfoPtr_normalization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr, "normalization");
			UpdatePredictorInput.NativeFieldInfoPtr_aspectMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr, "aspectMode");
			UpdatePredictorInput.NativeFieldInfoPtr_audioFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr, "audioFormat");
			UpdatePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpdatePredictorInput>.NativeClassPtr, 100663651);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00002833 File Offset: 0x00000A33
		public UpdatePredictorInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x000147AC File Offset: 0x000129AC
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x000147D5 File Offset: 0x000129D5
		public unsafe string tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_tag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x000147FC File Offset: 0x000129FC
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00014825 File Offset: 0x00012A25
		public unsafe string description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_description);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_description), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0001484C File Offset: 0x00012A4C
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x0001487E File Offset: 0x00012A7E
		public Nullable<AccessMode> access
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_access);
				return new Nullable<AccessMode>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<AccessMode>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_access), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<AccessMode>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x000148B4 File Offset: 0x00012AB4
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x000148DD File Offset: 0x00012ADD
		public unsafe string license
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_license);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_license), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00014904 File Offset: 0x00012B04
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x00014938 File Offset: 0x00012B38
		public unsafe Il2CppStringArray topics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_topics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_topics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00014960 File Offset: 0x00012B60
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x00014989 File Offset: 0x00012B89
		public unsafe string media
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_media);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_media), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x000149B0 File Offset: 0x00012BB0
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x000149E4 File Offset: 0x00012BE4
		public unsafe Il2CppStringArray labels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_labels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_labels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00014A0C File Offset: 0x00012C0C
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00014A40 File Offset: 0x00012C40
		public unsafe Normalization normalization
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_normalization);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Normalization>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_normalization), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00014A68 File Offset: 0x00012C68
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00014A9A File Offset: 0x00012C9A
		public Nullable<AspectMode> aspectMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_aspectMode);
				return new Nullable<AspectMode>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<AspectMode>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_aspectMode), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<AspectMode>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00014AD0 File Offset: 0x00012CD0
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00014B04 File Offset: 0x00012D04
		public unsafe AudioFormat audioFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_audioFormat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioFormat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdatePredictorInput.NativeFieldInfoPtr_audioFormat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeFieldInfoPtr_tag;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeFieldInfoPtr_description;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeFieldInfoPtr_access;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeFieldInfoPtr_license;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeFieldInfoPtr_topics;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeFieldInfoPtr_media;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeFieldInfoPtr_labels;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeFieldInfoPtr_normalization;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeFieldInfoPtr_aspectMode;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeFieldInfoPtr_audioFormat;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
