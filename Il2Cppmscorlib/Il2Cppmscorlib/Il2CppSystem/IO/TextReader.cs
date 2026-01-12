using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Text;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.IO
{
	// Token: 0x02000772 RID: 1906
	[Serializable]
	public class TextReader : MarshalByRefObject
	{
		// Token: 0x06005DE2 RID: 24034 RVA: 0x001FEFB8 File Offset: 0x001FD1B8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextReader()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextReader>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DE3 RID: 24035 RVA: 0x001FF004 File Offset: 0x001FD204
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368570, XrefRangeEnd = 1368574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextReader.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DE4 RID: 24036 RVA: 0x001FF054 File Offset: 0x001FD254
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1368578, RefRangeEnd = 1368589, XrefRangeStart = 1368574, XrefRangeEnd = 1368578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DE5 RID: 24037 RVA: 0x001FF098 File Offset: 0x001FD298
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005DE6 RID: 24038 RVA: 0x001FF0F8 File Offset: 0x001FD2F8
		[CallerCount(0)]
		public unsafe virtual int Peek()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextReader.NativeMethodInfoPtr_Peek_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DE7 RID: 24039 RVA: 0x001FF154 File Offset: 0x001FD354
		[CallerCount(0)]
		public unsafe virtual int Read()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextReader.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DE8 RID: 24040 RVA: 0x001FF1B0 File Offset: 0x001FD3B0
		[CallerCount(0)]
		public unsafe virtual int Read(Il2CppStructArray<char> buffer, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextReader.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_Il2CppStructArray_1_Char_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DE9 RID: 24041 RVA: 0x001FF248 File Offset: 0x001FD448
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1368613, RefRangeEnd = 1368614, XrefRangeStart = 1368589, XrefRangeEnd = 1368613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Read(Span<char> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextReader.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_Span_1_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005DEA RID: 24042 RVA: 0x001FF2C0 File Offset: 0x001FD4C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368614, XrefRangeEnd = 1368624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string ReadToEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextReader.NativeMethodInfoPtr_ReadToEnd_Public_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005DEB RID: 24043 RVA: 0x001FF318 File Offset: 0x001FD518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368624, XrefRangeEnd = 1368630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string ReadLine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextReader.NativeMethodInfoPtr_ReadLine_Public_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005DEC RID: 24044 RVA: 0x001FF370 File Offset: 0x001FD570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368630, XrefRangeEnd = 1368662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<string> ReadLineAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextReader.NativeMethodInfoPtr_ReadLineAsync_Public_Virtual_New_Task_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x06005DED RID: 24045 RVA: 0x001FF3D4 File Offset: 0x001FD5D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368662, XrefRangeEnd = 1368676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<string> ReadToEndAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextReader.NativeMethodInfoPtr_ReadToEndAsync_Public_Virtual_New_Task_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x06005DEE RID: 24046 RVA: 0x001FF438 File Offset: 0x001FD638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368676, XrefRangeEnd = 1368713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ValueTask<int> ReadAsyncInternal(Memory<char> buffer, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextReader.NativeMethodInfoPtr_ReadAsyncInternal_Internal_Virtual_New_ValueTask_1_Int32_Memory_1_Char_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTask<int>(intPtr);
		}

		// Token: 0x06005DEF RID: 24047 RVA: 0x001FF4C8 File Offset: 0x001FD6C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1368715, RefRangeEnd = 1368716, XrefRangeStart = 1368713, XrefRangeEnd = 1368715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TextReader Synchronized(TextReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.NativeMethodInfoPtr_Synchronized_Public_Static_TextReader_TextReader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr3) : null;
			}
		}

		// Token: 0x06005DF0 RID: 24048 RVA: 0x001FF528 File Offset: 0x001FD728
		// Note: this type is marked as 'beforefieldinit'.
		static TextReader()
		{
			Il2CppClassPointerStore<TextReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "TextReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextReader>.NativeClassPtr);
			TextReader.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextReader>.NativeClassPtr, "Null");
			TextReader.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675874);
			TextReader.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675875);
			TextReader.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675876);
			TextReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675877);
			TextReader.NativeMethodInfoPtr_Peek_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675878);
			TextReader.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675879);
			TextReader.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675880);
			TextReader.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_Span_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675881);
			TextReader.NativeMethodInfoPtr_ReadToEnd_Public_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675882);
			TextReader.NativeMethodInfoPtr_ReadLine_Public_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675883);
			TextReader.NativeMethodInfoPtr_ReadLineAsync_Public_Virtual_New_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675884);
			TextReader.NativeMethodInfoPtr_ReadToEndAsync_Public_Virtual_New_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675885);
			TextReader.NativeMethodInfoPtr_ReadAsyncInternal_Internal_Virtual_New_ValueTask_1_Int32_Memory_1_Char_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675886);
			TextReader.NativeMethodInfoPtr_Synchronized_Public_Static_TextReader_TextReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader>.NativeClassPtr, 100675887);
		}

		// Token: 0x06005DF1 RID: 24049 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		public TextReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170017D9 RID: 6105
		// (get) Token: 0x06005DF2 RID: 24050 RVA: 0x001FF684 File Offset: 0x001FD884
		// (set) Token: 0x06005DF3 RID: 24051 RVA: 0x001FF6AF File Offset: 0x001FD8AF
		public unsafe static TextReader Null
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextReader.NativeFieldInfoPtr_Null, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextReader.NativeFieldInfoPtr_Null, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004E44 RID: 20036
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04004E45 RID: 20037
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04004E46 RID: 20038
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0;

		// Token: 0x04004E47 RID: 20039
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04004E48 RID: 20040
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04004E49 RID: 20041
		private static readonly IntPtr NativeMethodInfoPtr_Peek_Public_Virtual_New_Int32_0;

		// Token: 0x04004E4A RID: 20042
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_0;

		// Token: 0x04004E4B RID: 20043
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04004E4C RID: 20044
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_Span_1_Char_0;

		// Token: 0x04004E4D RID: 20045
		private static readonly IntPtr NativeMethodInfoPtr_ReadToEnd_Public_Virtual_New_String_0;

		// Token: 0x04004E4E RID: 20046
		private static readonly IntPtr NativeMethodInfoPtr_ReadLine_Public_Virtual_New_String_0;

		// Token: 0x04004E4F RID: 20047
		private static readonly IntPtr NativeMethodInfoPtr_ReadLineAsync_Public_Virtual_New_Task_1_String_0;

		// Token: 0x04004E50 RID: 20048
		private static readonly IntPtr NativeMethodInfoPtr_ReadToEndAsync_Public_Virtual_New_Task_1_String_0;

		// Token: 0x04004E51 RID: 20049
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsyncInternal_Internal_Virtual_New_ValueTask_1_Int32_Memory_1_Char_CancellationToken_0;

		// Token: 0x04004E52 RID: 20050
		private static readonly IntPtr NativeMethodInfoPtr_Synchronized_Public_Static_TextReader_TextReader_0;

		// Token: 0x02000773 RID: 1907
		[Serializable]
		public sealed class NullTextReader : TextReader
		{
			// Token: 0x06005DF4 RID: 24052 RVA: 0x001FF6C4 File Offset: 0x001FD8C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368474, XrefRangeEnd = 1368478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NullTextReader()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextReader.NullTextReader>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.NullTextReader.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005DF5 RID: 24053 RVA: 0x001FF710 File Offset: 0x001FD910
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Read(Il2CppStructArray<char> buffer, int index, int count)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.NullTextReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06005DF6 RID: 24054 RVA: 0x001FF7A0 File Offset: 0x001FD9A0
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ReadLine()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.NullTextReader.NativeMethodInfoPtr_ReadLine_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06005DF7 RID: 24055 RVA: 0x001FF7EC File Offset: 0x001FD9EC
			// Note: this type is marked as 'beforefieldinit'.
			static NullTextReader()
			{
				Il2CppClassPointerStore<TextReader.NullTextReader>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextReader>.NativeClassPtr, "NullTextReader");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextReader.NullTextReader>.NativeClassPtr);
				TextReader.NullTextReader.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.NullTextReader>.NativeClassPtr, 100675889);
				TextReader.NullTextReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.NullTextReader>.NativeClassPtr, 100675890);
				TextReader.NullTextReader.NativeMethodInfoPtr_ReadLine_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.NullTextReader>.NativeClassPtr, 100675891);
			}

			// Token: 0x06005DF8 RID: 24056 RVA: 0x001FAFF0 File Offset: 0x001F91F0
			public NullTextReader(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04004E53 RID: 20051
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04004E54 RID: 20052
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

			// Token: 0x04004E55 RID: 20053
			private static readonly IntPtr NativeMethodInfoPtr_ReadLine_Public_Virtual_String_0;
		}

		// Token: 0x02000774 RID: 1908
		[Serializable]
		public sealed class SyncTextReader : TextReader
		{
			// Token: 0x06005DF9 RID: 24057 RVA: 0x001FF854 File Offset: 0x001FDA54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368478, XrefRangeEnd = 1368483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SyncTextReader(TextReader t)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.SyncTextReader.NativeMethodInfoPtr__ctor_Internal_Void_TextReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005DFA RID: 24058 RVA: 0x001FF8B8 File Offset: 0x001FDAB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Close()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.SyncTextReader.NativeMethodInfoPtr_Close_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005DFB RID: 24059 RVA: 0x001FF8FC File Offset: 0x001FDAFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368483, XrefRangeEnd = 1368486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Dispose(bool disposing)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref disposing;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.SyncTextReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005DFC RID: 24060 RVA: 0x001FF950 File Offset: 0x001FDB50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Peek()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.SyncTextReader.NativeMethodInfoPtr_Peek_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06005DFD RID: 24061 RVA: 0x001FF9A0 File Offset: 0x001FDBA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Read()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.SyncTextReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06005DFE RID: 24062 RVA: 0x001FF9F0 File Offset: 0x001FDBF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368486, XrefRangeEnd = 1368487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Read(Il2CppStructArray<char> buffer, int index, int count)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.SyncTextReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06005DFF RID: 24063 RVA: 0x001FFA80 File Offset: 0x001FDC80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ReadLine()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.SyncTextReader.NativeMethodInfoPtr_ReadLine_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06005E00 RID: 24064 RVA: 0x001FFACC File Offset: 0x001FDCCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ReadToEnd()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.SyncTextReader.NativeMethodInfoPtr_ReadToEnd_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06005E01 RID: 24065 RVA: 0x001FFB18 File Offset: 0x001FDD18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368487, XrefRangeEnd = 1368493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Task<string> ReadLineAsync()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.SyncTextReader.NativeMethodInfoPtr_ReadLineAsync_Public_Virtual_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}

			// Token: 0x06005E02 RID: 24066 RVA: 0x001FFB70 File Offset: 0x001FDD70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368493, XrefRangeEnd = 1368499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Task<string> ReadToEndAsync()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.SyncTextReader.NativeMethodInfoPtr_ReadToEndAsync_Public_Virtual_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}

			// Token: 0x06005E03 RID: 24067 RVA: 0x001FFBC8 File Offset: 0x001FDDC8
			// Note: this type is marked as 'beforefieldinit'.
			static SyncTextReader()
			{
				Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextReader>.NativeClassPtr, "SyncTextReader");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr);
				TextReader.SyncTextReader.NativeFieldInfoPtr__in = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr, "_in");
				TextReader.SyncTextReader.NativeMethodInfoPtr__ctor_Internal_Void_TextReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr, 100675892);
				TextReader.SyncTextReader.NativeMethodInfoPtr_Close_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr, 100675893);
				TextReader.SyncTextReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr, 100675894);
				TextReader.SyncTextReader.NativeMethodInfoPtr_Peek_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr, 100675895);
				TextReader.SyncTextReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr, 100675896);
				TextReader.SyncTextReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr, 100675897);
				TextReader.SyncTextReader.NativeMethodInfoPtr_ReadLine_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr, 100675898);
				TextReader.SyncTextReader.NativeMethodInfoPtr_ReadToEnd_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr, 100675899);
				TextReader.SyncTextReader.NativeMethodInfoPtr_ReadLineAsync_Public_Virtual_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr, 100675900);
				TextReader.SyncTextReader.NativeMethodInfoPtr_ReadToEndAsync_Public_Virtual_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.SyncTextReader>.NativeClassPtr, 100675901);
			}

			// Token: 0x06005E04 RID: 24068 RVA: 0x001FAFF0 File Offset: 0x001F91F0
			public SyncTextReader(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170017DA RID: 6106
			// (get) Token: 0x06005E05 RID: 24069 RVA: 0x001FFCD0 File Offset: 0x001FDED0
			// (set) Token: 0x06005E06 RID: 24070 RVA: 0x001FFD04 File Offset: 0x001FDF04
			public unsafe TextReader _in
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader.SyncTextReader.NativeFieldInfoPtr__in);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader.SyncTextReader.NativeFieldInfoPtr__in), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04004E56 RID: 20054
			private static readonly IntPtr NativeFieldInfoPtr__in;

			// Token: 0x04004E57 RID: 20055
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TextReader_0;

			// Token: 0x04004E58 RID: 20056
			private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_Void_0;

			// Token: 0x04004E59 RID: 20057
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

			// Token: 0x04004E5A RID: 20058
			private static readonly IntPtr NativeMethodInfoPtr_Peek_Public_Virtual_Int32_0;

			// Token: 0x04004E5B RID: 20059
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_0;

			// Token: 0x04004E5C RID: 20060
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

			// Token: 0x04004E5D RID: 20061
			private static readonly IntPtr NativeMethodInfoPtr_ReadLine_Public_Virtual_String_0;

			// Token: 0x04004E5E RID: 20062
			private static readonly IntPtr NativeMethodInfoPtr_ReadToEnd_Public_Virtual_String_0;

			// Token: 0x04004E5F RID: 20063
			private static readonly IntPtr NativeMethodInfoPtr_ReadLineAsync_Public_Virtual_Task_1_String_0;

			// Token: 0x04004E60 RID: 20064
			private static readonly IntPtr NativeMethodInfoPtr_ReadToEndAsync_Public_Virtual_Task_1_String_0;
		}

		// Token: 0x02000775 RID: 1909
		[ObfuscatedName("System.IO.TextReader/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique : Object
		{
			// Token: 0x06005E07 RID: 24071 RVA: 0x001FFD2C File Offset: 0x001FDF2C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E08 RID: 24072 RVA: 0x001FFD78 File Offset: 0x001FDF78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368499, XrefRangeEnd = 1368503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _ReadLineAsync_b__13_0(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeMethodInfoPtr__ReadLineAsync_b__13_0_Internal_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06005E09 RID: 24073 RVA: 0x001FFDDC File Offset: 0x001FDFDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368503, XrefRangeEnd = 1368510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _ReadAsyncInternal_b__17_0(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeMethodInfoPtr__ReadAsyncInternal_b__17_0_Internal_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06005E0A RID: 24074 RVA: 0x001FFE44 File Offset: 0x001FE044
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique()
			{
				Il2CppClassPointerStore<TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextReader>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique>.NativeClassPtr);
				TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique>.NativeClassPtr, "<>9");
				TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeFieldInfoPtr___9__13_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique>.NativeClassPtr, "<>9__13_0");
				TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeFieldInfoPtr___9__17_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique>.NativeClassPtr, "<>9__17_0");
				TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique>.NativeClassPtr, 100675903);
				TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeMethodInfoPtr__ReadLineAsync_b__13_0_Internal_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique>.NativeClassPtr, 100675904);
				TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeMethodInfoPtr__ReadAsyncInternal_b__17_0_Internal_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique>.NativeClassPtr, 100675905);
			}

			// Token: 0x06005E0B RID: 24075 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170017DB RID: 6107
			// (get) Token: 0x06005E0C RID: 24076 RVA: 0x001FFEE8 File Offset: 0x001FE0E8
			// (set) Token: 0x06005E0D RID: 24077 RVA: 0x001FFF13 File Offset: 0x001FE113
			public unsafe static TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017DC RID: 6108
			// (get) Token: 0x06005E0E RID: 24078 RVA: 0x001FFF28 File Offset: 0x001FE128
			// (set) Token: 0x06005E0F RID: 24079 RVA: 0x001FFF53 File Offset: 0x001FE153
			public unsafe static Func<Object, string> __9__13_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeFieldInfoPtr___9__13_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeFieldInfoPtr___9__13_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017DD RID: 6109
			// (get) Token: 0x06005E10 RID: 24080 RVA: 0x001FFF68 File Offset: 0x001FE168
			// (set) Token: 0x06005E11 RID: 24081 RVA: 0x001FFF93 File Offset: 0x001FE193
			public unsafe static Func<Object, int> __9__17_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeFieldInfoPtr___9__17_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TextReader.ObjectCompilerGeneratedNPrivateSealedObFu2StObInFu2ObUnique.NativeFieldInfoPtr___9__17_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04004E61 RID: 20065
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04004E62 RID: 20066
			private static readonly IntPtr NativeFieldInfoPtr___9__13_0;

			// Token: 0x04004E63 RID: 20067
			private static readonly IntPtr NativeFieldInfoPtr___9__17_0;

			// Token: 0x04004E64 RID: 20068
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04004E65 RID: 20069
			private static readonly IntPtr NativeMethodInfoPtr__ReadLineAsync_b__13_0_Internal_String_Object_0;

			// Token: 0x04004E66 RID: 20070
			private static readonly IntPtr NativeMethodInfoPtr__ReadAsyncInternal_b__17_0_Internal_Int32_Object_0;
		}

		// Token: 0x02000776 RID: 1910
		[ObfuscatedName("System.IO.TextReader/<ReadToEndAsync>d__14")]
		public sealed class _ReadToEndAsync_d__14 : ValueType
		{
			// Token: 0x06005E12 RID: 24082 RVA: 0x001FFFA8 File Offset: 0x001FE1A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368510, XrefRangeEnd = 1368564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader._ReadToEndAsync_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005E13 RID: 24083 RVA: 0x001FFFF0 File Offset: 0x001FE1F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368564, XrefRangeEnd = 1368570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextReader._ReadToEndAsync_d__14.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005E14 RID: 24084 RVA: 0x00200050 File Offset: 0x001FE250
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadToEndAsync_d__14()
			{
				Il2CppClassPointerStore<TextReader._ReadToEndAsync_d__14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextReader>.NativeClassPtr, "<ReadToEndAsync>d__14");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextReader._ReadToEndAsync_d__14>.NativeClassPtr);
				TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextReader._ReadToEndAsync_d__14>.NativeClassPtr, "<>1__state");
				TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextReader._ReadToEndAsync_d__14>.NativeClassPtr, "<>t__builder");
				TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr_field_Public_TextReader_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextReader._ReadToEndAsync_d__14>.NativeClassPtr, "<>4__this");
				TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr__sb_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextReader._ReadToEndAsync_d__14>.NativeClassPtr, "<sb>5__2");
				TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr__chars_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextReader._ReadToEndAsync_d__14>.NativeClassPtr, "<chars>5__3");
				TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextReader._ReadToEndAsync_d__14>.NativeClassPtr, "<>u__1");
				TextReader._ReadToEndAsync_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader._ReadToEndAsync_d__14>.NativeClassPtr, 100675906);
				TextReader._ReadToEndAsync_d__14.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextReader._ReadToEndAsync_d__14>.NativeClassPtr, 100675907);
			}

			// Token: 0x06005E15 RID: 24085 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _ReadToEndAsync_d__14(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005E16 RID: 24086 RVA: 0x0020011B File Offset: 0x001FE31B
			public _ReadToEndAsync_d__14()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextReader._ReadToEndAsync_d__14>.NativeClassPtr))
			{
			}

			// Token: 0x170017DE RID: 6110
			// (get) Token: 0x06005E17 RID: 24087 RVA: 0x00200130 File Offset: 0x001FE330
			// (set) Token: 0x06005E18 RID: 24088 RVA: 0x00200158 File Offset: 0x001FE358
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170017DF RID: 6111
			// (get) Token: 0x06005E19 RID: 24089 RVA: 0x0020017C File Offset: 0x001FE37C
			// (set) Token: 0x06005E1A RID: 24090 RVA: 0x002001AE File Offset: 0x001FE3AE
			public AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder<string>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder<string>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder<string>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170017E0 RID: 6112
			// (get) Token: 0x06005E1B RID: 24091 RVA: 0x002001E4 File Offset: 0x001FE3E4
			// (set) Token: 0x06005E1C RID: 24092 RVA: 0x00200218 File Offset: 0x001FE418
			public unsafe TextReader field_Public_TextReader_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr_field_Public_TextReader_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr_field_Public_TextReader_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017E1 RID: 6113
			// (get) Token: 0x06005E1D RID: 24093 RVA: 0x00200240 File Offset: 0x001FE440
			// (set) Token: 0x06005E1E RID: 24094 RVA: 0x00200274 File Offset: 0x001FE474
			public unsafe StringBuilder _sb_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr__sb_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr__sb_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017E2 RID: 6114
			// (get) Token: 0x06005E1F RID: 24095 RVA: 0x0020029C File Offset: 0x001FE49C
			// (set) Token: 0x06005E20 RID: 24096 RVA: 0x002002D0 File Offset: 0x001FE4D0
			public unsafe Il2CppStructArray<char> _chars_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr__chars_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr__chars_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017E3 RID: 6115
			// (get) Token: 0x06005E21 RID: 24097 RVA: 0x002002F8 File Offset: 0x001FE4F8
			// (set) Token: 0x06005E22 RID: 24098 RVA: 0x0020032A File Offset: 0x001FE52A
			public ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr___u__1);
					return new ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextReader._ReadToEndAsync_d__14.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04004E67 RID: 20071
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004E68 RID: 20072
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004E69 RID: 20073
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_TextReader_0;

			// Token: 0x04004E6A RID: 20074
			private static readonly IntPtr NativeFieldInfoPtr__sb_5__2;

			// Token: 0x04004E6B RID: 20075
			private static readonly IntPtr NativeFieldInfoPtr__chars_5__3;

			// Token: 0x04004E6C RID: 20076
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004E6D RID: 20077
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004E6E RID: 20078
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
