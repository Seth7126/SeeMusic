using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003BB RID: 955
	public sealed class RijndaelManagedTransform : Object
	{
		// Token: 0x06002E19 RID: 11801 RVA: 0x001052F8 File Offset: 0x001034F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1313258, RefRangeEnd = 1313261, XrefRangeStart = 1313218, XrefRangeEnd = 1313258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RijndaelManagedTransform(Il2CppStructArray<byte> rgbKey, CipherMode mode, Il2CppStructArray<byte> rgbIV, int blockSize, int feedbackSize, PaddingMode PaddingValue, RijndaelManagedTransformMode transformMode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgbKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rgbIV);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blockSize;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref feedbackSize;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref PaddingValue;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transformMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_CipherMode_Il2CppStructArray_1_Byte_Int32_Int32_PaddingMode_RijndaelManagedTransformMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E1A RID: 11802 RVA: 0x001053D4 File Offset: 0x001035D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313261, XrefRangeEnd = 1313273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x00105418 File Offset: 0x00103618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313273, XrefRangeEnd = 1313285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06002E1C RID: 11804 RVA: 0x0010546C File Offset: 0x0010366C
		public unsafe int InputBlockSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_get_InputBlockSize_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06002E1D RID: 11805 RVA: 0x001054BC File Offset: 0x001036BC
		public unsafe int OutputBlockSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_get_OutputBlockSize_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06002E1E RID: 11806 RVA: 0x0010550C File Offset: 0x0010370C
		public unsafe bool CanTransformMultipleBlocks
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_get_CanTransformMultipleBlocks_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E1F RID: 11807 RVA: 0x0010555C File Offset: 0x0010375C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313285, XrefRangeEnd = 1313289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int TransformBlock(Il2CppStructArray<byte> inputBuffer, int inputOffset, int inputCount, Il2CppStructArray<byte> outputBuffer, int outputOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outputBuffer);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outputOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_TransformBlock_Public_Virtual_Final_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x00105614 File Offset: 0x00103814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313289, XrefRangeEnd = 1313296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> TransformFinalBlock(Il2CppStructArray<byte> inputBuffer, int inputOffset, int inputCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_TransformFinalBlock_Public_Virtual_Final_New_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06002E21 RID: 11809 RVA: 0x001056A8 File Offset: 0x001038A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1313299, RefRangeEnd = 1313300, XrefRangeStart = 1313296, XrefRangeEnd = 1313299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E22 RID: 11810 RVA: 0x001056EC File Offset: 0x001038EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313300, XrefRangeEnd = 1313345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int EncryptData(Il2CppStructArray<byte> inputBuffer, int inputOffset, int inputCount, ref Il2CppStructArray<byte> outputBuffer, int outputOffset, PaddingMode paddingMode, bool fLast)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outputBuffer);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outputOffset;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paddingMode;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fLast;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_EncryptData_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Il2CppStructArray_1_Byte_Int32_PaddingMode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x001057CC File Offset: 0x001039CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1313380, RefRangeEnd = 1313383, XrefRangeStart = 1313345, XrefRangeEnd = 1313380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int DecryptData(Il2CppStructArray<byte> inputBuffer, int inputOffset, int inputCount, ref Il2CppStructArray<byte> outputBuffer, int outputOffset, PaddingMode paddingMode, bool fLast)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outputBuffer);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outputOffset;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paddingMode;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fLast;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_DecryptData_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Il2CppStructArray_1_Byte_Int32_PaddingMode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x001058AC File Offset: 0x00103AAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1313383, RefRangeEnd = 1313384, XrefRangeStart = 1313383, XrefRangeEnd = 1313383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Enc(int* encryptindex, int* encryptKeyExpansion, int* T, int* TF, int* work, int* temp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(encryptindex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encryptKeyExpansion);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(T);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(TF);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(work);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(temp);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_Enc_Private_Void_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E25 RID: 11813 RVA: 0x00105980 File Offset: 0x00103B80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1313384, RefRangeEnd = 1313385, XrefRangeStart = 1313384, XrefRangeEnd = 1313384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dec(int* decryptindex, int* decryptKeyExpansion, int* iT, int* iTF, int* work, int* temp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decryptindex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(decryptKeyExpansion);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(iT);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(iTF);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(work);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(temp);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_Dec_Private_Void_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x00105A54 File Offset: 0x00103C54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1313410, RefRangeEnd = 1313411, XrefRangeStart = 1313385, XrefRangeEnd = 1313410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateKeyExpansion(Il2CppStructArray<byte> rgbKey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgbKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_GenerateKeyExpansion_Private_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x00105AB0 File Offset: 0x00103CB0
		[CallerCount(0)]
		public unsafe static int rot1(int val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_rot1_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E28 RID: 11816 RVA: 0x00105B04 File Offset: 0x00103D04
		[CallerCount(0)]
		public unsafe static int rot2(int val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_rot2_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x00105B58 File Offset: 0x00103D58
		[CallerCount(0)]
		public unsafe static int rot3(int val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_rot3_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x00105BAC File Offset: 0x00103DAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1313415, RefRangeEnd = 1313418, XrefRangeStart = 1313411, XrefRangeEnd = 1313415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SubWord(int a)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_SubWord_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x00105C00 File Offset: 0x00103E00
		[CallerCount(0)]
		public unsafe static int MulX(int x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RijndaelManagedTransform.NativeMethodInfoPtr_MulX_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x00105C54 File Offset: 0x00103E54
		// Note: this type is marked as 'beforefieldinit'.
		static RijndaelManagedTransform()
		{
			Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RijndaelManagedTransform");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr);
			RijndaelManagedTransform.NativeFieldInfoPtr_m_cipherMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_cipherMode");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_paddingValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_paddingValue");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_transformMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_transformMode");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_blockSizeBits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_blockSizeBits");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_blockSizeBytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_blockSizeBytes");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_inputBlockSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_inputBlockSize");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_outputBlockSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_outputBlockSize");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_encryptKeyExpansion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_encryptKeyExpansion");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_decryptKeyExpansion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_decryptKeyExpansion");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_Nr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_Nr");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_Nb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_Nb");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_Nk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_Nk");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_encryptindex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_encryptindex");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_decryptindex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_decryptindex");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_IV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_IV");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_lastBlockBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_lastBlockBuffer");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_depadBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_depadBuffer");
			RijndaelManagedTransform.NativeFieldInfoPtr_m_shiftRegister = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "m_shiftRegister");
			RijndaelManagedTransform.NativeFieldInfoPtr_s_Sbox = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "s_Sbox");
			RijndaelManagedTransform.NativeFieldInfoPtr_s_Rcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "s_Rcon");
			RijndaelManagedTransform.NativeFieldInfoPtr_s_T = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "s_T");
			RijndaelManagedTransform.NativeFieldInfoPtr_s_TF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "s_TF");
			RijndaelManagedTransform.NativeFieldInfoPtr_s_iT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "s_iT");
			RijndaelManagedTransform.NativeFieldInfoPtr_s_iTF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, "s_iTF");
			RijndaelManagedTransform.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_CipherMode_Il2CppStructArray_1_Byte_Int32_Int32_PaddingMode_RijndaelManagedTransformMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669839);
			RijndaelManagedTransform.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669840);
			RijndaelManagedTransform.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669841);
			RijndaelManagedTransform.NativeMethodInfoPtr_get_InputBlockSize_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669842);
			RijndaelManagedTransform.NativeMethodInfoPtr_get_OutputBlockSize_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669843);
			RijndaelManagedTransform.NativeMethodInfoPtr_get_CanTransformMultipleBlocks_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669844);
			RijndaelManagedTransform.NativeMethodInfoPtr_TransformBlock_Public_Virtual_Final_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669845);
			RijndaelManagedTransform.NativeMethodInfoPtr_TransformFinalBlock_Public_Virtual_Final_New_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669846);
			RijndaelManagedTransform.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669847);
			RijndaelManagedTransform.NativeMethodInfoPtr_EncryptData_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Il2CppStructArray_1_Byte_Int32_PaddingMode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669848);
			RijndaelManagedTransform.NativeMethodInfoPtr_DecryptData_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Il2CppStructArray_1_Byte_Int32_PaddingMode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669849);
			RijndaelManagedTransform.NativeMethodInfoPtr_Enc_Private_Void_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669850);
			RijndaelManagedTransform.NativeMethodInfoPtr_Dec_Private_Void_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669851);
			RijndaelManagedTransform.NativeMethodInfoPtr_GenerateKeyExpansion_Private_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669852);
			RijndaelManagedTransform.NativeMethodInfoPtr_rot1_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669853);
			RijndaelManagedTransform.NativeMethodInfoPtr_rot2_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669854);
			RijndaelManagedTransform.NativeMethodInfoPtr_rot3_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669855);
			RijndaelManagedTransform.NativeMethodInfoPtr_SubWord_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669856);
			RijndaelManagedTransform.NativeMethodInfoPtr_MulX_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RijndaelManagedTransform>.NativeClassPtr, 100669857);
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x0000215C File Offset: 0x0000035C
		public RijndaelManagedTransform(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06002E2E RID: 11822 RVA: 0x00105FE0 File Offset: 0x001041E0
		// (set) Token: 0x06002E2F RID: 11823 RVA: 0x00106008 File Offset: 0x00104208
		public unsafe CipherMode m_cipherMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_cipherMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_cipherMode)) = value;
			}
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06002E30 RID: 11824 RVA: 0x0010602C File Offset: 0x0010422C
		// (set) Token: 0x06002E31 RID: 11825 RVA: 0x00106054 File Offset: 0x00104254
		public unsafe PaddingMode m_paddingValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_paddingValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_paddingValue)) = value;
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06002E32 RID: 11826 RVA: 0x00106078 File Offset: 0x00104278
		// (set) Token: 0x06002E33 RID: 11827 RVA: 0x001060A0 File Offset: 0x001042A0
		public unsafe RijndaelManagedTransformMode m_transformMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_transformMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_transformMode)) = value;
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06002E34 RID: 11828 RVA: 0x001060C4 File Offset: 0x001042C4
		// (set) Token: 0x06002E35 RID: 11829 RVA: 0x001060EC File Offset: 0x001042EC
		public unsafe int m_blockSizeBits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_blockSizeBits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_blockSizeBits)) = value;
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06002E36 RID: 11830 RVA: 0x00106110 File Offset: 0x00104310
		// (set) Token: 0x06002E37 RID: 11831 RVA: 0x00106138 File Offset: 0x00104338
		public unsafe int m_blockSizeBytes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_blockSizeBytes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_blockSizeBytes)) = value;
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06002E38 RID: 11832 RVA: 0x0010615C File Offset: 0x0010435C
		// (set) Token: 0x06002E39 RID: 11833 RVA: 0x00106184 File Offset: 0x00104384
		public unsafe int m_inputBlockSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_inputBlockSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_inputBlockSize)) = value;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06002E3A RID: 11834 RVA: 0x001061A8 File Offset: 0x001043A8
		// (set) Token: 0x06002E3B RID: 11835 RVA: 0x001061D0 File Offset: 0x001043D0
		public unsafe int m_outputBlockSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_outputBlockSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_outputBlockSize)) = value;
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06002E3C RID: 11836 RVA: 0x001061F4 File Offset: 0x001043F4
		// (set) Token: 0x06002E3D RID: 11837 RVA: 0x00106228 File Offset: 0x00104428
		public unsafe Il2CppStructArray<int> m_encryptKeyExpansion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_encryptKeyExpansion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_encryptKeyExpansion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06002E3E RID: 11838 RVA: 0x00106250 File Offset: 0x00104450
		// (set) Token: 0x06002E3F RID: 11839 RVA: 0x00106284 File Offset: 0x00104484
		public unsafe Il2CppStructArray<int> m_decryptKeyExpansion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_decryptKeyExpansion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_decryptKeyExpansion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06002E40 RID: 11840 RVA: 0x001062AC File Offset: 0x001044AC
		// (set) Token: 0x06002E41 RID: 11841 RVA: 0x001062D4 File Offset: 0x001044D4
		public unsafe int m_Nr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_Nr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_Nr)) = value;
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06002E42 RID: 11842 RVA: 0x001062F8 File Offset: 0x001044F8
		// (set) Token: 0x06002E43 RID: 11843 RVA: 0x00106320 File Offset: 0x00104520
		public unsafe int m_Nb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_Nb);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_Nb)) = value;
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06002E44 RID: 11844 RVA: 0x00106344 File Offset: 0x00104544
		// (set) Token: 0x06002E45 RID: 11845 RVA: 0x0010636C File Offset: 0x0010456C
		public unsafe int m_Nk
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_Nk);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_Nk)) = value;
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06002E46 RID: 11846 RVA: 0x00106390 File Offset: 0x00104590
		// (set) Token: 0x06002E47 RID: 11847 RVA: 0x001063C4 File Offset: 0x001045C4
		public unsafe Il2CppStructArray<int> m_encryptindex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_encryptindex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_encryptindex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06002E48 RID: 11848 RVA: 0x001063EC File Offset: 0x001045EC
		// (set) Token: 0x06002E49 RID: 11849 RVA: 0x00106420 File Offset: 0x00104620
		public unsafe Il2CppStructArray<int> m_decryptindex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_decryptindex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_decryptindex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06002E4A RID: 11850 RVA: 0x00106448 File Offset: 0x00104648
		// (set) Token: 0x06002E4B RID: 11851 RVA: 0x0010647C File Offset: 0x0010467C
		public unsafe Il2CppStructArray<int> m_IV
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_IV);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_IV), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06002E4C RID: 11852 RVA: 0x001064A4 File Offset: 0x001046A4
		// (set) Token: 0x06002E4D RID: 11853 RVA: 0x001064D8 File Offset: 0x001046D8
		public unsafe Il2CppStructArray<int> m_lastBlockBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_lastBlockBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_lastBlockBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06002E4E RID: 11854 RVA: 0x00106500 File Offset: 0x00104700
		// (set) Token: 0x06002E4F RID: 11855 RVA: 0x00106534 File Offset: 0x00104734
		public unsafe Il2CppStructArray<byte> m_depadBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_depadBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_depadBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06002E50 RID: 11856 RVA: 0x0010655C File Offset: 0x0010475C
		// (set) Token: 0x06002E51 RID: 11857 RVA: 0x00106590 File Offset: 0x00104790
		public unsafe Il2CppStructArray<byte> m_shiftRegister
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_shiftRegister);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RijndaelManagedTransform.NativeFieldInfoPtr_m_shiftRegister), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06002E52 RID: 11858 RVA: 0x001065B8 File Offset: 0x001047B8
		// (set) Token: 0x06002E53 RID: 11859 RVA: 0x001065E3 File Offset: 0x001047E3
		public unsafe static Il2CppStructArray<byte> s_Sbox
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RijndaelManagedTransform.NativeFieldInfoPtr_s_Sbox, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RijndaelManagedTransform.NativeFieldInfoPtr_s_Sbox, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06002E54 RID: 11860 RVA: 0x001065F8 File Offset: 0x001047F8
		// (set) Token: 0x06002E55 RID: 11861 RVA: 0x00106623 File Offset: 0x00104823
		public unsafe static Il2CppStructArray<int> s_Rcon
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RijndaelManagedTransform.NativeFieldInfoPtr_s_Rcon, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RijndaelManagedTransform.NativeFieldInfoPtr_s_Rcon, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06002E56 RID: 11862 RVA: 0x00106638 File Offset: 0x00104838
		// (set) Token: 0x06002E57 RID: 11863 RVA: 0x00106663 File Offset: 0x00104863
		public unsafe static Il2CppStructArray<int> s_T
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RijndaelManagedTransform.NativeFieldInfoPtr_s_T, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RijndaelManagedTransform.NativeFieldInfoPtr_s_T, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06002E58 RID: 11864 RVA: 0x00106678 File Offset: 0x00104878
		// (set) Token: 0x06002E59 RID: 11865 RVA: 0x001066A3 File Offset: 0x001048A3
		public unsafe static Il2CppStructArray<int> s_TF
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RijndaelManagedTransform.NativeFieldInfoPtr_s_TF, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RijndaelManagedTransform.NativeFieldInfoPtr_s_TF, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06002E5A RID: 11866 RVA: 0x001066B8 File Offset: 0x001048B8
		// (set) Token: 0x06002E5B RID: 11867 RVA: 0x001066E3 File Offset: 0x001048E3
		public unsafe static Il2CppStructArray<int> s_iT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RijndaelManagedTransform.NativeFieldInfoPtr_s_iT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RijndaelManagedTransform.NativeFieldInfoPtr_s_iT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06002E5C RID: 11868 RVA: 0x001066F8 File Offset: 0x001048F8
		// (set) Token: 0x06002E5D RID: 11869 RVA: 0x00106723 File Offset: 0x00104923
		public unsafe static Il2CppStructArray<int> s_iTF
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RijndaelManagedTransform.NativeFieldInfoPtr_s_iTF, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RijndaelManagedTransform.NativeFieldInfoPtr_s_iTF, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002893 RID: 10387
		private static readonly IntPtr NativeFieldInfoPtr_m_cipherMode;

		// Token: 0x04002894 RID: 10388
		private static readonly IntPtr NativeFieldInfoPtr_m_paddingValue;

		// Token: 0x04002895 RID: 10389
		private static readonly IntPtr NativeFieldInfoPtr_m_transformMode;

		// Token: 0x04002896 RID: 10390
		private static readonly IntPtr NativeFieldInfoPtr_m_blockSizeBits;

		// Token: 0x04002897 RID: 10391
		private static readonly IntPtr NativeFieldInfoPtr_m_blockSizeBytes;

		// Token: 0x04002898 RID: 10392
		private static readonly IntPtr NativeFieldInfoPtr_m_inputBlockSize;

		// Token: 0x04002899 RID: 10393
		private static readonly IntPtr NativeFieldInfoPtr_m_outputBlockSize;

		// Token: 0x0400289A RID: 10394
		private static readonly IntPtr NativeFieldInfoPtr_m_encryptKeyExpansion;

		// Token: 0x0400289B RID: 10395
		private static readonly IntPtr NativeFieldInfoPtr_m_decryptKeyExpansion;

		// Token: 0x0400289C RID: 10396
		private static readonly IntPtr NativeFieldInfoPtr_m_Nr;

		// Token: 0x0400289D RID: 10397
		private static readonly IntPtr NativeFieldInfoPtr_m_Nb;

		// Token: 0x0400289E RID: 10398
		private static readonly IntPtr NativeFieldInfoPtr_m_Nk;

		// Token: 0x0400289F RID: 10399
		private static readonly IntPtr NativeFieldInfoPtr_m_encryptindex;

		// Token: 0x040028A0 RID: 10400
		private static readonly IntPtr NativeFieldInfoPtr_m_decryptindex;

		// Token: 0x040028A1 RID: 10401
		private static readonly IntPtr NativeFieldInfoPtr_m_IV;

		// Token: 0x040028A2 RID: 10402
		private static readonly IntPtr NativeFieldInfoPtr_m_lastBlockBuffer;

		// Token: 0x040028A3 RID: 10403
		private static readonly IntPtr NativeFieldInfoPtr_m_depadBuffer;

		// Token: 0x040028A4 RID: 10404
		private static readonly IntPtr NativeFieldInfoPtr_m_shiftRegister;

		// Token: 0x040028A5 RID: 10405
		private static readonly IntPtr NativeFieldInfoPtr_s_Sbox;

		// Token: 0x040028A6 RID: 10406
		private static readonly IntPtr NativeFieldInfoPtr_s_Rcon;

		// Token: 0x040028A7 RID: 10407
		private static readonly IntPtr NativeFieldInfoPtr_s_T;

		// Token: 0x040028A8 RID: 10408
		private static readonly IntPtr NativeFieldInfoPtr_s_TF;

		// Token: 0x040028A9 RID: 10409
		private static readonly IntPtr NativeFieldInfoPtr_s_iT;

		// Token: 0x040028AA RID: 10410
		private static readonly IntPtr NativeFieldInfoPtr_s_iTF;

		// Token: 0x040028AB RID: 10411
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_CipherMode_Il2CppStructArray_1_Byte_Int32_Int32_PaddingMode_RijndaelManagedTransformMode_0;

		// Token: 0x040028AC RID: 10412
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040028AD RID: 10413
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0;

		// Token: 0x040028AE RID: 10414
		private static readonly IntPtr NativeMethodInfoPtr_get_InputBlockSize_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040028AF RID: 10415
		private static readonly IntPtr NativeMethodInfoPtr_get_OutputBlockSize_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040028B0 RID: 10416
		private static readonly IntPtr NativeMethodInfoPtr_get_CanTransformMultipleBlocks_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040028B1 RID: 10417
		private static readonly IntPtr NativeMethodInfoPtr_TransformBlock_Public_Virtual_Final_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040028B2 RID: 10418
		private static readonly IntPtr NativeMethodInfoPtr_TransformFinalBlock_Public_Virtual_Final_New_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040028B3 RID: 10419
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x040028B4 RID: 10420
		private static readonly IntPtr NativeMethodInfoPtr_EncryptData_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Il2CppStructArray_1_Byte_Int32_PaddingMode_Boolean_0;

		// Token: 0x040028B5 RID: 10421
		private static readonly IntPtr NativeMethodInfoPtr_DecryptData_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Il2CppStructArray_1_Byte_Int32_PaddingMode_Boolean_0;

		// Token: 0x040028B6 RID: 10422
		private static readonly IntPtr NativeMethodInfoPtr_Enc_Private_Void_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_0;

		// Token: 0x040028B7 RID: 10423
		private static readonly IntPtr NativeMethodInfoPtr_Dec_Private_Void_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_ptr_Int32_0;

		// Token: 0x040028B8 RID: 10424
		private static readonly IntPtr NativeMethodInfoPtr_GenerateKeyExpansion_Private_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040028B9 RID: 10425
		private static readonly IntPtr NativeMethodInfoPtr_rot1_Private_Static_Int32_Int32_0;

		// Token: 0x040028BA RID: 10426
		private static readonly IntPtr NativeMethodInfoPtr_rot2_Private_Static_Int32_Int32_0;

		// Token: 0x040028BB RID: 10427
		private static readonly IntPtr NativeMethodInfoPtr_rot3_Private_Static_Int32_Int32_0;

		// Token: 0x040028BC RID: 10428
		private static readonly IntPtr NativeMethodInfoPtr_SubWord_Private_Static_Int32_Int32_0;

		// Token: 0x040028BD RID: 10429
		private static readonly IntPtr NativeMethodInfoPtr_MulX_Private_Static_Int32_Int32_0;
	}
}
