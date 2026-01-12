using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x0200001D RID: 29
	public class DataColumnChangeEventArgs : EventArgs
	{
		// Token: 0x060001A1 RID: 417 RVA: 0x0000BDC8 File Offset: 0x00009FC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679618, RefRangeEnd = 679619, XrefRangeStart = 679613, XrefRangeEnd = 679618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumnChangeEventArgs(DataRow row)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataColumnChangeEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnChangeEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000BE2C File Offset: 0x0000A02C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679626, RefRangeEnd = 679627, XrefRangeStart = 679619, XrefRangeEnd = 679626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumnChangeEventArgs(DataRow row, DataColumn column, Object value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataColumnChangeEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(column);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnChangeEventArgs.NativeMethodInfoPtr__ctor_Public_Void_DataRow_DataColumn_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000BEC0 File Offset: 0x0000A0C0
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000BF18 File Offset: 0x0000A118
		public unsafe Object ProposedValue
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnChangeEventArgs.NativeMethodInfoPtr_get_ProposedValue_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnChangeEventArgs.NativeMethodInfoPtr_set_ProposedValue_Public_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000BF74 File Offset: 0x0000A174
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679629, RefRangeEnd = 679630, XrefRangeStart = 679627, XrefRangeEnd = 679629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeColumnChangeEvent(DataColumn column, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnChangeEventArgs.NativeMethodInfoPtr_InitializeColumnChangeEvent_Internal_Void_DataColumn_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000BFE8 File Offset: 0x0000A1E8
		// Note: this type is marked as 'beforefieldinit'.
		static DataColumnChangeEventArgs()
		{
			Il2CppClassPointerStore<DataColumnChangeEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataColumnChangeEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataColumnChangeEventArgs>.NativeClassPtr);
			DataColumnChangeEventArgs.NativeFieldInfoPtr__column = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnChangeEventArgs>.NativeClassPtr, "_column");
			DataColumnChangeEventArgs.NativeFieldInfoPtr_field_Private_DataRow_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnChangeEventArgs>.NativeClassPtr, "<Row>k__BackingField");
			DataColumnChangeEventArgs.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnChangeEventArgs>.NativeClassPtr, "<ProposedValue>k__BackingField");
			DataColumnChangeEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnChangeEventArgs>.NativeClassPtr, 100663550);
			DataColumnChangeEventArgs.NativeMethodInfoPtr__ctor_Public_Void_DataRow_DataColumn_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnChangeEventArgs>.NativeClassPtr, 100663551);
			DataColumnChangeEventArgs.NativeMethodInfoPtr_get_ProposedValue_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnChangeEventArgs>.NativeClassPtr, 100663552);
			DataColumnChangeEventArgs.NativeMethodInfoPtr_set_ProposedValue_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnChangeEventArgs>.NativeClassPtr, 100663553);
			DataColumnChangeEventArgs.NativeMethodInfoPtr_InitializeColumnChangeEvent_Internal_Void_DataColumn_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnChangeEventArgs>.NativeClassPtr, 100663554);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
		public DataColumnChangeEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000C0C4 File Offset: 0x0000A2C4
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		public unsafe DataColumn _column
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnChangeEventArgs.NativeFieldInfoPtr__column);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnChangeEventArgs.NativeFieldInfoPtr__column), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001AA RID: 426 RVA: 0x0000C120 File Offset: 0x0000A320
		// (set) Token: 0x060001AB RID: 427 RVA: 0x0000C154 File Offset: 0x0000A354
		public unsafe DataRow field_Private_DataRow_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnChangeEventArgs.NativeFieldInfoPtr_field_Private_DataRow_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnChangeEventArgs.NativeFieldInfoPtr_field_Private_DataRow_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001AC RID: 428 RVA: 0x0000C17C File Offset: 0x0000A37C
		// (set) Token: 0x060001AD RID: 429 RVA: 0x0000C1B0 File Offset: 0x0000A3B0
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnChangeEventArgs.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnChangeEventArgs.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeFieldInfoPtr__column;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DataRow_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataRow_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataRow_DataColumn_Object_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_get_ProposedValue_Public_get_Object_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_set_ProposedValue_Public_set_Void_Object_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_InitializeColumnChangeEvent_Internal_Void_DataColumn_Object_0;
	}
}
