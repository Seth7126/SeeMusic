using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000065 RID: 101
	public sealed class AsyncReadManagerRequestMetric : ValueType
	{
		// Token: 0x060001A6 RID: 422 RVA: 0x00006688 File Offset: 0x00004888
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncReadManagerRequestMetric()
		{
			Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.IO.LowLevel.Unsafe", "AsyncReadManagerRequestMetric");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr);
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<AssetName>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<FileName>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<OffsetBytes>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt64_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<SizeBytes>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt64_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<AssetTypeId>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt64_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<CurrentBytesRead>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<BatchReadCount>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<IsBatchRead>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_ProcessingState_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<State>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_FileReadType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<ReadType>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Priority_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<PriorityLevel>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_AssetLoadingSubsystem_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<Subsystem>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<RequestTimeMicroseconds>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Double_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<TimeInQueueMicroseconds>k__BackingField");
			AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Double_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr, "<TotalTimeMicroseconds>k__BackingField");
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00004B12 File Offset: 0x00002D12
		public AsyncReadManagerRequestMetric(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000067E4 File Offset: 0x000049E4
		public AsyncReadManagerRequestMetric()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncReadManagerRequestMetric>.NativeClassPtr))
		{
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x000067F8 File Offset: 0x000049F8
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00006821 File Offset: 0x00004A21
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00006848 File Offset: 0x00004A48
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00006871 File Offset: 0x00004A71
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00006898 File Offset: 0x00004A98
		// (set) Token: 0x060001AE RID: 430 RVA: 0x000068C0 File Offset: 0x00004AC0
		public unsafe ulong field_Private_UInt64_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt64_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt64_0)) = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001AF RID: 431 RVA: 0x000068E4 File Offset: 0x00004AE4
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x0000690C File Offset: 0x00004B0C
		public unsafe ulong field_Private_UInt64_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt64_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt64_1)) = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00006930 File Offset: 0x00004B30
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00006958 File Offset: 0x00004B58
		public unsafe ulong field_Private_UInt64_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt64_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt64_2)) = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000697C File Offset: 0x00004B7C
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x000069A4 File Offset: 0x00004BA4
		public unsafe ulong field_Private_UInt64_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt64_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt64_3)) = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x000069C8 File Offset: 0x00004BC8
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x000069F0 File Offset: 0x00004BF0
		public unsafe uint field_Private_UInt32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_UInt32_0)) = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00006A14 File Offset: 0x00004C14
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00006A3C File Offset: 0x00004C3C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00006A60 File Offset: 0x00004C60
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00006A88 File Offset: 0x00004C88
		public unsafe ProcessingState field_Private_ProcessingState_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_ProcessingState_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_ProcessingState_0)) = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00006AAC File Offset: 0x00004CAC
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00006AD4 File Offset: 0x00004CD4
		public unsafe FileReadType field_Private_FileReadType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_FileReadType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_FileReadType_0)) = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00006AF8 File Offset: 0x00004CF8
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00006B20 File Offset: 0x00004D20
		public unsafe Priority field_Private_Priority_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Priority_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Priority_0)) = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00006B44 File Offset: 0x00004D44
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00006B6C File Offset: 0x00004D6C
		public unsafe AssetLoadingSubsystem field_Private_AssetLoadingSubsystem_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_AssetLoadingSubsystem_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_AssetLoadingSubsystem_0)) = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00006B90 File Offset: 0x00004D90
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x00006BB8 File Offset: 0x00004DB8
		public unsafe double field_Private_Double_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Double_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Double_0)) = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00006BDC File Offset: 0x00004DDC
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x00006C04 File Offset: 0x00004E04
		public unsafe double field_Private_Double_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Double_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Double_1)) = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00006C28 File Offset: 0x00004E28
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x00006C50 File Offset: 0x00004E50
		public unsafe double field_Private_Double_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Double_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadManagerRequestMetric.NativeFieldInfoPtr_field_Private_Double_2)) = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000386C File Offset: 0x00001A6C
		public string AssetName
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000386C File Offset: 0x00001A6C
		public string FileName
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000386C File Offset: 0x00001A6C
		public ulong OffsetBytes
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000386C File Offset: 0x00001A6C
		public ulong SizeBytes
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000386C File Offset: 0x00001A6C
		public ulong AssetTypeId
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000386C File Offset: 0x00001A6C
		public ulong CurrentBytesRead
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000386C File Offset: 0x00001A6C
		public uint BatchReadCount
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001CE RID: 462 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool IsBatchRead
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000386C File Offset: 0x00001A6C
		public ProcessingState State
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000386C File Offset: 0x00001A6C
		public FileReadType ReadType
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000386C File Offset: 0x00001A6C
		public Priority PriorityLevel
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000386C File Offset: 0x00001A6C
		public AssetLoadingSubsystem Subsystem
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000386C File Offset: 0x00001A6C
		public double RequestTimeMicroseconds
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000386C File Offset: 0x00001A6C
		public double TimeInQueueMicroseconds
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000386C File Offset: 0x00001A6C
		public double TotalTimeMicroseconds
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UInt64_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UInt64_1;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UInt64_2;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UInt64_3;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UInt32_0;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ProcessingState_0;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FileReadType_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Priority_0;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_AssetLoadingSubsystem_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_1;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_2;
	}
}
