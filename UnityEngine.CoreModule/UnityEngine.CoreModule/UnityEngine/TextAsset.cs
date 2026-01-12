using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;

namespace UnityEngine
{
	// Token: 0x020005A6 RID: 1446
	public class TextAsset : Object
	{
		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001DE8 RID: 7656 RVA: 0x0006027C File Offset: 0x0005E47C
		public unsafe Il2CppStructArray<byte> bytes
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 810229, RefRangeEnd = 810256, XrefRangeStart = 810227, XrefRangeEnd = 810229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset.NativeMethodInfoPtr_get_bytes_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001DE9 RID: 7657 RVA: 0x000602D4 File Offset: 0x0005E4D4
		public unsafe string text
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 810259, RefRangeEnd = 810270, XrefRangeStart = 810256, XrefRangeEnd = 810259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset.NativeMethodInfoPtr_get_text_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x00060320 File Offset: 0x0005E520
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 810259, RefRangeEnd = 810270, XrefRangeStart = 810259, XrefRangeEnd = 810270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextAsset.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x00060378 File Offset: 0x0005E578
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 810287, RefRangeEnd = 810289, XrefRangeStart = 810270, XrefRangeEnd = 810287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DecodeString(Il2CppStructArray<byte> bytes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset.NativeMethodInfoPtr_DecodeString_Internal_Static_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001DEC RID: 7660 RVA: 0x000603CC File Offset: 0x0005E5CC
		// Note: this type is marked as 'beforefieldinit'.
		static TextAsset()
		{
			Il2CppClassPointerStore<TextAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "TextAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextAsset>.NativeClassPtr);
			TextAsset.NativeMethodInfoPtr_get_bytes_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, 100665499);
			TextAsset.NativeMethodInfoPtr_get_text_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, 100665500);
			TextAsset.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, 100665501);
			TextAsset.NativeMethodInfoPtr_DecodeString_Internal_Static_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, 100665502);
			TextAsset.GetPreviewBytesDelegateField = IL2CPP.ResolveICall<TextAsset.GetPreviewBytesDelegate>("UnityEngine.TextAsset::GetPreviewBytes");
			TextAsset.Internal_CreateInstanceDelegateField = IL2CPP.ResolveICall<TextAsset.Internal_CreateInstanceDelegate>("UnityEngine.TextAsset::Internal_CreateInstance");
			TextAsset.GetDataPtrDelegateField = IL2CPP.ResolveICall<TextAsset.GetDataPtrDelegate>("UnityEngine.TextAsset::GetDataPtr");
			TextAsset.GetDataSizeDelegateField = IL2CPP.ResolveICall<TextAsset.GetDataSizeDelegate>("UnityEngine.TextAsset::GetDataSize");
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public TextAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x00060488 File Offset: 0x0005E688
		public Il2CppStructArray<byte> GetPreviewBytes(int maxByteCount)
		{
			IntPtr intPtr = TextAsset.GetPreviewBytesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), maxByteCount);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
		}

		// Token: 0x06001DEF RID: 7663 RVA: 0x000604C1 File Offset: 0x0005E6C1
		public static void Internal_CreateInstance(TextAsset self, string text)
		{
			TextAsset.Internal_CreateInstanceDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self), IL2CPP.ManagedStringToIl2Cpp(text));
		}

		// Token: 0x06001DF0 RID: 7664 RVA: 0x000604DF File Offset: 0x0005E6DF
		public IntPtr GetDataPtr()
		{
			return TextAsset.GetDataPtrDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x000604F1 File Offset: 0x0005E6F1
		public long GetDataSize()
		{
			return TextAsset.GetDataSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001DF2 RID: 7666 RVA: 0x00060503 File Offset: 0x0005E703
		public long dataSize
		{
			get
			{
				return this.GetDataSize();
			}
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x0006050C File Offset: 0x0005E70C
		public string GetPreview(int maxChars)
		{
			return TextAsset.DecodeString(this.GetPreviewBytes(maxChars * 4));
		}

		// Token: 0x040012BD RID: 4797
		private static readonly IntPtr NativeMethodInfoPtr_get_bytes_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x040012BE RID: 4798
		private static readonly IntPtr NativeMethodInfoPtr_get_text_Public_get_String_0;

		// Token: 0x040012BF RID: 4799
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040012C0 RID: 4800
		private static readonly IntPtr NativeMethodInfoPtr_DecodeString_Internal_Static_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x040012C1 RID: 4801
		private static readonly TextAsset.GetPreviewBytesDelegate GetPreviewBytesDelegateField;

		// Token: 0x040012C2 RID: 4802
		private static readonly TextAsset.Internal_CreateInstanceDelegate Internal_CreateInstanceDelegateField;

		// Token: 0x040012C3 RID: 4803
		private static readonly TextAsset.GetDataPtrDelegate GetDataPtrDelegateField;

		// Token: 0x040012C4 RID: 4804
		private static readonly TextAsset.GetDataSizeDelegate GetDataSizeDelegateField;

		// Token: 0x020005A7 RID: 1447
		public static class EncodingUtility : Object
		{
			// Token: 0x06001DF4 RID: 7668 RVA: 0x0006052C File Offset: 0x0005E72C
			// Note: this type is marked as 'beforefieldinit'.
			static EncodingUtility()
			{
				Il2CppClassPointerStore<TextAsset.EncodingUtility>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, "EncodingUtility");
				TextAsset.EncodingUtility.NativeFieldInfoPtr_encodingLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset.EncodingUtility>.NativeClassPtr, "encodingLookup");
				TextAsset.EncodingUtility.NativeFieldInfoPtr_targetEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset.EncodingUtility>.NativeClassPtr, "targetEncoding");
			}

			// Token: 0x06001DF5 RID: 7669 RVA: 0x000039F2 File Offset: 0x00001BF2
			public EncodingUtility(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700044C RID: 1100
			// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x0006056C File Offset: 0x0005E76C
			// (set) Token: 0x06001DF7 RID: 7671 RVA: 0x00060597 File Offset: 0x0005E797
			public unsafe static Il2CppReferenceArray<KeyValuePair<Il2CppStructArray<byte>, Encoding>> encodingLookup
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TextAsset.EncodingUtility.NativeFieldInfoPtr_encodingLookup, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeyValuePair<Il2CppStructArray<byte>, Encoding>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TextAsset.EncodingUtility.NativeFieldInfoPtr_encodingLookup, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700044D RID: 1101
			// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x000605AC File Offset: 0x0005E7AC
			// (set) Token: 0x06001DF9 RID: 7673 RVA: 0x000605D7 File Offset: 0x0005E7D7
			public unsafe static Encoding targetEncoding
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TextAsset.EncodingUtility.NativeFieldInfoPtr_targetEncoding, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TextAsset.EncodingUtility.NativeFieldInfoPtr_targetEncoding, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040012C5 RID: 4805
			private static readonly IntPtr NativeFieldInfoPtr_encodingLookup;

			// Token: 0x040012C6 RID: 4806
			private static readonly IntPtr NativeFieldInfoPtr_targetEncoding;
		}

		// Token: 0x020005A8 RID: 1448
		public enum CreateOptions
		{
			// Token: 0x040012C8 RID: 4808
			None,
			// Token: 0x040012C9 RID: 4809
			CreateNativeObject
		}

		// Token: 0x020005A9 RID: 1449
		// (Invoke) Token: 0x06001DFB RID: 7675
		private delegate IntPtr GetPreviewBytesDelegate(IntPtr @this, int maxByteCount);

		// Token: 0x020005AA RID: 1450
		// (Invoke) Token: 0x06001DFD RID: 7677
		private delegate void Internal_CreateInstanceDelegate(IntPtr self, IntPtr text);

		// Token: 0x020005AB RID: 1451
		// (Invoke) Token: 0x06001DFF RID: 7679
		private delegate IntPtr GetDataPtrDelegate(IntPtr @this);

		// Token: 0x020005AC RID: 1452
		// (Invoke) Token: 0x06001E01 RID: 7681
		private delegate long GetDataSizeDelegate(IntPtr @this);
	}
}
