using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified.Utils
{
	// Token: 0x020000C8 RID: 200
	public class CircularBuffer : Object
	{
		// Token: 0x06000F7C RID: 3964 RVA: 0x000460BC File Offset: 0x000442BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953492, XrefRangeEnd = 953503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CircularBuffer(int size)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularBuffer.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x0004611C File Offset: 0x0004431C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953503, XrefRangeEnd = 953513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Write(Il2CppStructArray<byte> data, int offset, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularBuffer.NativeMethodInfoPtr_Write_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x000461AC File Offset: 0x000443AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953513, XrefRangeEnd = 953523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Read(Il2CppStructArray<byte> data, int offset, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularBuffer.NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x0004623C File Offset: 0x0004443C
		public unsafe int MaxLength
		{
			[CallerCount(167)]
			[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularBuffer.NativeMethodInfoPtr_get_MaxLength_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x0004628C File Offset: 0x0004448C
		public unsafe int Count
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularBuffer.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x000462DC File Offset: 0x000444DC
		[CallerCount(0)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularBuffer.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00046320 File Offset: 0x00044520
		[CallerCount(0)]
		public unsafe void Advance(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircularBuffer.NativeMethodInfoPtr_Advance_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x00046374 File Offset: 0x00044574
		// Note: this type is marked as 'beforefieldinit'.
		static CircularBuffer()
		{
			Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Utils", "CircularBuffer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr);
			CircularBuffer.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr, "buffer");
			CircularBuffer.NativeFieldInfoPtr_writePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr, "writePosition");
			CircularBuffer.NativeFieldInfoPtr_readPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr, "readPosition");
			CircularBuffer.NativeFieldInfoPtr_byteCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr, "byteCount");
			CircularBuffer.NativeFieldInfoPtr_lockObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr, "lockObject");
			CircularBuffer.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr, 100664895);
			CircularBuffer.NativeMethodInfoPtr_Write_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr, 100664896);
			CircularBuffer.NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr, 100664897);
			CircularBuffer.NativeMethodInfoPtr_get_MaxLength_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr, 100664898);
			CircularBuffer.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr, 100664899);
			CircularBuffer.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr, 100664900);
			CircularBuffer.NativeMethodInfoPtr_Advance_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircularBuffer>.NativeClassPtr, 100664901);
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x000024BB File Offset: 0x000006BB
		public CircularBuffer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x00046494 File Offset: 0x00044694
		// (set) Token: 0x06000F86 RID: 3974 RVA: 0x000464C8 File Offset: 0x000446C8
		public unsafe Il2CppStructArray<byte> buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularBuffer.NativeFieldInfoPtr_buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularBuffer.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x000464F0 File Offset: 0x000446F0
		// (set) Token: 0x06000F88 RID: 3976 RVA: 0x00046518 File Offset: 0x00044718
		public unsafe int writePosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularBuffer.NativeFieldInfoPtr_writePosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularBuffer.NativeFieldInfoPtr_writePosition)) = value;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x0004653C File Offset: 0x0004473C
		// (set) Token: 0x06000F8A RID: 3978 RVA: 0x00046564 File Offset: 0x00044764
		public unsafe int readPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularBuffer.NativeFieldInfoPtr_readPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularBuffer.NativeFieldInfoPtr_readPosition)) = value;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x00046588 File Offset: 0x00044788
		// (set) Token: 0x06000F8C RID: 3980 RVA: 0x000465B0 File Offset: 0x000447B0
		public unsafe int byteCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularBuffer.NativeFieldInfoPtr_byteCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularBuffer.NativeFieldInfoPtr_byteCount)) = value;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x000465D4 File Offset: 0x000447D4
		// (set) Token: 0x06000F8E RID: 3982 RVA: 0x00046608 File Offset: 0x00044808
		public unsafe Object lockObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularBuffer.NativeFieldInfoPtr_lockObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CircularBuffer.NativeFieldInfoPtr_lockObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C33 RID: 3123
		private static readonly IntPtr NativeFieldInfoPtr_buffer;

		// Token: 0x04000C34 RID: 3124
		private static readonly IntPtr NativeFieldInfoPtr_writePosition;

		// Token: 0x04000C35 RID: 3125
		private static readonly IntPtr NativeFieldInfoPtr_readPosition;

		// Token: 0x04000C36 RID: 3126
		private static readonly IntPtr NativeFieldInfoPtr_byteCount;

		// Token: 0x04000C37 RID: 3127
		private static readonly IntPtr NativeFieldInfoPtr_lockObject;

		// Token: 0x04000C38 RID: 3128
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000C39 RID: 3129
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000C3A RID: 3130
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000C3B RID: 3131
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxLength_Public_get_Int32_0;

		// Token: 0x04000C3C RID: 3132
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04000C3D RID: 3133
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04000C3E RID: 3134
		private static readonly IntPtr NativeMethodInfoPtr_Advance_Public_Void_Int32_0;
	}
}
