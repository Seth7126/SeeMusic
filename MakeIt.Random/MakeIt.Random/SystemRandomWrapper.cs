using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x02000234 RID: 564
	public class SystemRandomWrapper : Random
	{
		// Token: 0x06000F30 RID: 3888 RVA: 0x0006009C File Offset: 0x0005E29C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 986154, RefRangeEnd = 986155, XrefRangeStart = 986149, XrefRangeEnd = 986154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SystemRandomWrapper(IRandom random)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SystemRandomWrapper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandomWrapper.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00060100 File Offset: 0x0005E300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986155, XrefRangeEnd = 986156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override double Sample()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SystemRandomWrapper.NativeMethodInfoPtr_Sample_Protected_Virtual_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x0006015C File Offset: 0x0005E35C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986156, XrefRangeEnd = 986157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SystemRandomWrapper.NativeMethodInfoPtr_Next_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x000601B8 File Offset: 0x0005E3B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986157, XrefRangeEnd = 986158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Next(int minValue, int maxValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minValue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SystemRandomWrapper.NativeMethodInfoPtr_Next_Public_Virtual_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00060238 File Offset: 0x0005E438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986158, XrefRangeEnd = 986164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void NextBytes(Il2CppStructArray<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SystemRandomWrapper.NativeMethodInfoPtr_NextBytes_Public_Virtual_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0006029C File Offset: 0x0005E49C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override double NextDouble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SystemRandomWrapper.NativeMethodInfoPtr_NextDouble_Public_Virtual_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x000602F8 File Offset: 0x0005E4F8
		// Note: this type is marked as 'beforefieldinit'.
		static SystemRandomWrapper()
		{
			Il2CppClassPointerStore<SystemRandomWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "SystemRandomWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SystemRandomWrapper>.NativeClassPtr);
			SystemRandomWrapper.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SystemRandomWrapper>.NativeClassPtr, "_random");
			SystemRandomWrapper.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandomWrapper>.NativeClassPtr, 100665464);
			SystemRandomWrapper.NativeMethodInfoPtr_Sample_Protected_Virtual_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandomWrapper>.NativeClassPtr, 100665465);
			SystemRandomWrapper.NativeMethodInfoPtr_Next_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandomWrapper>.NativeClassPtr, 100665466);
			SystemRandomWrapper.NativeMethodInfoPtr_Next_Public_Virtual_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandomWrapper>.NativeClassPtr, 100665467);
			SystemRandomWrapper.NativeMethodInfoPtr_NextBytes_Public_Virtual_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandomWrapper>.NativeClassPtr, 100665468);
			SystemRandomWrapper.NativeMethodInfoPtr_NextDouble_Public_Virtual_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandomWrapper>.NativeClassPtr, 100665469);
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x000603B4 File Offset: 0x0005E5B4
		public SystemRandomWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x000603C0 File Offset: 0x0005E5C0
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x000603F4 File Offset: 0x0005E5F4
		public unsafe IRandom _random
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SystemRandomWrapper.NativeFieldInfoPtr__random);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SystemRandomWrapper.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B3D RID: 2877
		private static readonly IntPtr NativeFieldInfoPtr__random;

		// Token: 0x04000B3E RID: 2878
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

		// Token: 0x04000B3F RID: 2879
		private static readonly IntPtr NativeMethodInfoPtr_Sample_Protected_Virtual_Double_0;

		// Token: 0x04000B40 RID: 2880
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Int32_0;

		// Token: 0x04000B41 RID: 2881
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Int32_Int32_Int32_0;

		// Token: 0x04000B42 RID: 2882
		private static readonly IntPtr NativeMethodInfoPtr_NextBytes_Public_Virtual_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B43 RID: 2883
		private static readonly IntPtr NativeMethodInfoPtr_NextDouble_Public_Virtual_Double_0;
	}
}
