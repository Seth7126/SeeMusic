using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Function.Types
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public class Predictor : Object
	{
		// Token: 0x060000CA RID: 202 RVA: 0x00004CE4 File Offset: 0x00002EE4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Predictor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Predictor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Predictor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004D30 File Offset: 0x00002F30
		// Note: this type is marked as 'beforefieldinit'.
		static Predictor()
		{
			Il2CppClassPointerStore<Predictor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Types", "Predictor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Predictor>.NativeClassPtr);
			Predictor.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "tag");
			Predictor.NativeFieldInfoPtr_owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "owner");
			Predictor.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "name");
			Predictor.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "type");
			Predictor.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "status");
			Predictor.NativeFieldInfoPtr_predictions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "predictions");
			Predictor.NativeFieldInfoPtr_created = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "created");
			Predictor.NativeFieldInfoPtr_description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "description");
			Predictor.NativeFieldInfoPtr_card = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "card");
			Predictor.NativeFieldInfoPtr_media = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "media");
			Predictor.NativeFieldInfoPtr_acceleration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "acceleration");
			Predictor.NativeFieldInfoPtr_signature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "signature");
			Predictor.NativeFieldInfoPtr_error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "error");
			Predictor.NativeFieldInfoPtr_license = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "license");
			Predictor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Predictor>.NativeClassPtr, 100663335);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000025B8 File Offset: 0x000007B8
		public Predictor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00004E8C File Offset: 0x0000308C
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00004EB5 File Offset: 0x000030B5
		public unsafe string tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_tag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00004EDC File Offset: 0x000030DC
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00004F10 File Offset: 0x00003110
		public unsafe Profile owner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_owner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Profile>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_owner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00004F38 File Offset: 0x00003138
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00004F61 File Offset: 0x00003161
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00004F88 File Offset: 0x00003188
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00004FB0 File Offset: 0x000031B0
		public unsafe PredictorType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00004FD4 File Offset: 0x000031D4
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00004FFC File Offset: 0x000031FC
		public unsafe PredictorStatus status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_status);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_status)) = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00005020 File Offset: 0x00003220
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00005048 File Offset: 0x00003248
		public unsafe int predictions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_predictions);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_predictions)) = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x0000506C File Offset: 0x0000326C
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00005094 File Offset: 0x00003294
		public unsafe DateTime created
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_created);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_created)) = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000DB RID: 219 RVA: 0x000050B8 File Offset: 0x000032B8
		// (set) Token: 0x060000DC RID: 220 RVA: 0x000050E1 File Offset: 0x000032E1
		public unsafe string description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_description);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_description), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00005108 File Offset: 0x00003308
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00005131 File Offset: 0x00003331
		public unsafe string card
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_card);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_card), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00005158 File Offset: 0x00003358
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00005181 File Offset: 0x00003381
		public unsafe string media
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_media);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_media), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x000051A8 File Offset: 0x000033A8
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x000051DC File Offset: 0x000033DC
		public unsafe Nullable<Acceleration> acceleration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_acceleration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<Acceleration>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_acceleration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00005204 File Offset: 0x00003404
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00005238 File Offset: 0x00003438
		public unsafe Signature signature
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_signature);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Signature>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_signature), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00005260 File Offset: 0x00003460
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00005289 File Offset: 0x00003489
		public unsafe string error
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_error);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_error), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000052B0 File Offset: 0x000034B0
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x000052D9 File Offset: 0x000034D9
		public unsafe string license
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_license);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_license), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_tag;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeFieldInfoPtr_owner;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeFieldInfoPtr_status;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeFieldInfoPtr_predictions;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeFieldInfoPtr_created;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeFieldInfoPtr_description;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeFieldInfoPtr_card;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeFieldInfoPtr_media;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeFieldInfoPtr_acceleration;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeFieldInfoPtr_signature;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeFieldInfoPtr_error;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeFieldInfoPtr_license;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
