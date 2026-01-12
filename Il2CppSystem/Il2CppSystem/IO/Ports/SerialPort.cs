using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.ComponentModel;

namespace Il2CppSystem.IO.Ports
{
	// Token: 0x0200038A RID: 906
	public class SerialPort : Component
	{
		// Token: 0x06003318 RID: 13080 RVA: 0x0010370C File Offset: 0x0010190C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 619894, RefRangeEnd = 619896, XrefRangeStart = 619891, XrefRangeEnd = 619894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerialPort(string portName, int baudRate)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerialPort>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(portName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baudRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerialPort.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x00103784 File Offset: 0x00101984
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 619899, RefRangeEnd = 619900, XrefRangeStart = 619896, XrefRangeEnd = 619899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerialPort.NativeMethodInfoPtr_Close_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x001037C8 File Offset: 0x001019C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 619903, RefRangeEnd = 619905, XrefRangeStart = 619900, XrefRangeEnd = 619903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetPortNames()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerialPort.NativeMethodInfoPtr_GetPortNames_Public_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x00103810 File Offset: 0x00101A10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 619908, RefRangeEnd = 619909, XrefRangeStart = 619905, XrefRangeEnd = 619908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Open()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerialPort.NativeMethodInfoPtr_Open_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x00103854 File Offset: 0x00101A54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 619912, RefRangeEnd = 619913, XrefRangeStart = 619909, XrefRangeEnd = 619912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(Il2CppStructArray<byte> buffer, int offset, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerialPort.NativeMethodInfoPtr_Write_Public_Void_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x001038D4 File Offset: 0x00101AD4
		// Note: this type is marked as 'beforefieldinit'.
		static SerialPort()
		{
			Il2CppClassPointerStore<SerialPort>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.IO.Ports", "SerialPort");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerialPort>.NativeClassPtr);
			SerialPort.NativeFieldInfoPtr_InfiniteTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerialPort>.NativeClassPtr, "InfiniteTimeout");
			SerialPort.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerialPort>.NativeClassPtr, 100669590);
			SerialPort.NativeMethodInfoPtr_Close_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerialPort>.NativeClassPtr, 100669591);
			SerialPort.NativeMethodInfoPtr_GetPortNames_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerialPort>.NativeClassPtr, 100669592);
			SerialPort.NativeMethodInfoPtr_Open_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerialPort>.NativeClassPtr, 100669593);
			SerialPort.NativeMethodInfoPtr_Write_Public_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerialPort>.NativeClassPtr, 100669594);
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x00030B70 File Offset: 0x0002ED70
		public SerialPort(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x0600331F RID: 13087 RVA: 0x0010397C File Offset: 0x00101B7C
		// (set) Token: 0x06003320 RID: 13088 RVA: 0x0010399A File Offset: 0x00101B9A
		public unsafe static int InfiniteTimeout
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SerialPort.NativeFieldInfoPtr_InfiniteTimeout, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SerialPort.NativeFieldInfoPtr_InfiniteTimeout, (void*)(&value));
			}
		}

		// Token: 0x04002798 RID: 10136
		private static readonly IntPtr NativeFieldInfoPtr_InfiniteTimeout;

		// Token: 0x04002799 RID: 10137
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

		// Token: 0x0400279A RID: 10138
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Void_0;

		// Token: 0x0400279B RID: 10139
		private static readonly IntPtr NativeMethodInfoPtr_GetPortNames_Public_Static_Il2CppStringArray_0;

		// Token: 0x0400279C RID: 10140
		private static readonly IntPtr NativeMethodInfoPtr_Open_Public_Void_0;

		// Token: 0x0400279D RID: 10141
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;
	}
}
