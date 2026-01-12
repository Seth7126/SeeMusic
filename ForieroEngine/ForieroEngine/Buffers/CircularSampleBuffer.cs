using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ForieroEngine.Buffers
{
	// Token: 0x020000B9 RID: 185
	public class CircularSampleBuffer : Object
	{
		// Token: 0x0600057A RID: 1402 RVA: 0x0001ACE0 File Offset: 0x00018EE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116909, XrefRangeEnd = 1116914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CircularSampleBuffer(int size)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularSampleBuffer.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0001AD40 File Offset: 0x00018F40
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x0001AD90 File Offset: 0x00018F90
		public unsafe int Count
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularSampleBuffer.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularSampleBuffer.NativeMethodInfoPtr_set_Count_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001ADE4 File Offset: 0x00018FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116914, XrefRangeEnd = 1116919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularSampleBuffer.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001AE28 File Offset: 0x00019028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116919, XrefRangeEnd = 1116925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Write(Il2CppStructArray<float> data, int offset, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularSampleBuffer.NativeMethodInfoPtr_Write_Public_Int32_Il2CppStructArray_1_Single_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001AEB8 File Offset: 0x000190B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116925, XrefRangeEnd = 1116931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Read(Il2CppStructArray<float> data, int offset, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularSampleBuffer.NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Single_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001AF48 File Offset: 0x00019148
		// Note: this type is marked as 'beforefieldinit'.
		static CircularSampleBuffer()
		{
			Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Buffers", "CircularSampleBuffer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr);
			CircularSampleBuffer.NativeFieldInfoPtr__buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr, "_buffer");
			CircularSampleBuffer.NativeFieldInfoPtr__writePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr, "_writePosition");
			CircularSampleBuffer.NativeFieldInfoPtr__readPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr, "_readPosition");
			CircularSampleBuffer.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr, "<Count>k__BackingField");
			CircularSampleBuffer.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr, 100663850);
			CircularSampleBuffer.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr, 100663851);
			CircularSampleBuffer.NativeMethodInfoPtr_set_Count_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr, 100663852);
			CircularSampleBuffer.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr, 100663853);
			CircularSampleBuffer.NativeMethodInfoPtr_Write_Public_Int32_Il2CppStructArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr, 100663854);
			CircularSampleBuffer.NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularSampleBuffer>.NativeClassPtr, 100663855);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00004557 File Offset: 0x00002757
		public CircularSampleBuffer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0001B040 File Offset: 0x00019240
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x0001B074 File Offset: 0x00019274
		public unsafe Il2CppStructArray<float> _buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularSampleBuffer.NativeFieldInfoPtr__buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularSampleBuffer.NativeFieldInfoPtr__buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0001B09C File Offset: 0x0001929C
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x0001B0C4 File Offset: 0x000192C4
		public unsafe int _writePosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularSampleBuffer.NativeFieldInfoPtr__writePosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularSampleBuffer.NativeFieldInfoPtr__writePosition)) = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0001B0E8 File Offset: 0x000192E8
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x0001B110 File Offset: 0x00019310
		public unsafe int _readPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularSampleBuffer.NativeFieldInfoPtr__readPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularSampleBuffer.NativeFieldInfoPtr__readPosition)) = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x0001B134 File Offset: 0x00019334
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x0001B15C File Offset: 0x0001935C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularSampleBuffer.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularSampleBuffer.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeFieldInfoPtr__buffer;

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeFieldInfoPtr__writePosition;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeFieldInfoPtr__readPosition;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeMethodInfoPtr_set_Count_Private_set_Void_Int32_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Int32_Il2CppStructArray_1_Single_Int32_Int32_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Single_Int32_Int32_0;
	}
}
