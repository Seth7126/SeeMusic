using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Text
{
	// Token: 0x0200035A RID: 858
	[Serializable]
	public sealed class StringBuilder : Object
	{
		// Token: 0x06002857 RID: 10327 RVA: 0x000E6CB4 File Offset: 0x000E4EB4
		[CallerCount(201)]
		[CachedScanResults(RefRangeStart = 1303636, RefRangeEnd = 1303837, XrefRangeStart = 1303631, XrefRangeEnd = 1303636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x000E6D00 File Offset: 0x000E4F00
		[CallerCount(170)]
		[CachedScanResults(RefRangeStart = 1303838, RefRangeEnd = 1304008, XrefRangeStart = 1303837, XrefRangeEnd = 1303838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder(int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x000E6D60 File Offset: 0x000E4F60
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 1304010, RefRangeEnd = 1304035, XrefRangeStart = 1304008, XrefRangeEnd = 1304010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder(string value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600285A RID: 10330 RVA: 0x000E6DC4 File Offset: 0x000E4FC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1304037, RefRangeEnd = 1304038, XrefRangeStart = 1304035, XrefRangeEnd = 1304037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder(string value, int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600285B RID: 10331 RVA: 0x000E6E3C File Offset: 0x000E503C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1304088, RefRangeEnd = 1304092, XrefRangeStart = 1304038, XrefRangeEnd = 1304088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder(string value, int startIndex, int length, int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x000E6ED8 File Offset: 0x000E50D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1304127, RefRangeEnd = 1304128, XrefRangeStart = 1304092, XrefRangeEnd = 1304127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder(int capacity, int maxCapacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxCapacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x000E6F48 File Offset: 0x000E5148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1304128, XrefRangeEnd = 1304185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600285E RID: 10334 RVA: 0x000E6FC8 File Offset: 0x000E51C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1304185, XrefRangeEnd = 1304205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x0600285F RID: 10335 RVA: 0x000E7040 File Offset: 0x000E5240
		public unsafe int Capacity
		{
			[CallerCount(46)]
			[CachedScanResults(RefRangeStart = 1304205, RefRangeEnd = 1304251, XrefRangeStart = 1304205, XrefRangeEnd = 1304205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_get_Capacity_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06002860 RID: 10336 RVA: 0x000E7090 File Offset: 0x000E5290
		public unsafe int MaxCapacity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_get_MaxCapacity_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002861 RID: 10337 RVA: 0x000E70E0 File Offset: 0x000E52E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1304251, XrefRangeEnd = 1304255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002862 RID: 10338 RVA: 0x000E712C File Offset: 0x000E532C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1304260, RefRangeEnd = 1304264, XrefRangeStart = 1304255, XrefRangeEnd = 1304260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(int startIndex, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_ToString_Public_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002863 RID: 10339 RVA: 0x000E719C File Offset: 0x000E539C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1304265, RefRangeEnd = 1304272, XrefRangeStart = 1304264, XrefRangeEnd = 1304265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Clear_Public_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06002864 RID: 10340 RVA: 0x000E71F4 File Offset: 0x000E53F4
		// (set) Token: 0x06002865 RID: 10341 RVA: 0x000E7244 File Offset: 0x000E5444
		public unsafe int Length
		{
			[CallerCount(148)]
			[CachedScanResults(RefRangeStart = 1304272, RefRangeEnd = 1304420, XrefRangeStart = 1304272, XrefRangeEnd = 1304272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_get_Length_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(73)]
			[CachedScanResults(RefRangeStart = 1304422, RefRangeEnd = 1304495, XrefRangeStart = 1304420, XrefRangeEnd = 1304422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_set_Length_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000837 RID: 2103
		[IndexerName("Chars")]
		public unsafe char this[int index]
		{
			[CallerCount(58)]
			[CachedScanResults(RefRangeStart = 1304496, RefRangeEnd = 1304554, XrefRangeStart = 1304495, XrefRangeEnd = 1304496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_get_Chars_Public_get_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
			[CallerCount(26)]
			[CachedScanResults(RefRangeStart = 1304555, RefRangeEnd = 1304581, XrefRangeStart = 1304554, XrefRangeEnd = 1304555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_set_Chars_Public_set_Void_Int32_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002868 RID: 10344 RVA: 0x000E7364 File Offset: 0x000E5564
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1304583, RefRangeEnd = 1304590, XrefRangeStart = 1304581, XrefRangeEnd = 1304583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(char value, int repeatCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref repeatCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002869 RID: 10345 RVA: 0x000E73E0 File Offset: 0x000E55E0
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 1304591, RefRangeEnd = 1304638, XrefRangeStart = 1304590, XrefRangeEnd = 1304591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(Il2CppStructArray<char> value, int startIndex, int charCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x0600286A RID: 10346 RVA: 0x000E7474 File Offset: 0x000E5674
		[CallerCount(1085)]
		[CachedScanResults(RefRangeStart = 1304640, RefRangeEnd = 1305725, XrefRangeStart = 1304638, XrefRangeEnd = 1304640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x0600286B RID: 10347 RVA: 0x000E74E4 File Offset: 0x000E56E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1305725, XrefRangeEnd = 1305728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendHelper(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_AppendHelper_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600286C RID: 10348 RVA: 0x000E7540 File Offset: 0x000E5740
		[CallerCount(41)]
		[CachedScanResults(RefRangeStart = 1305730, RefRangeEnd = 1305771, XrefRangeStart = 1305728, XrefRangeEnd = 1305730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(string value, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x0600286D RID: 10349 RVA: 0x000E75D4 File Offset: 0x000E57D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1305772, RefRangeEnd = 1305773, XrefRangeStart = 1305771, XrefRangeEnd = 1305772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(StringBuilder value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x000E7644 File Offset: 0x000E5844
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1305787, RefRangeEnd = 1305788, XrefRangeStart = 1305773, XrefRangeEnd = 1305787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder AppendCore(StringBuilder value, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_AppendCore_Private_StringBuilder_StringBuilder_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x000E76D8 File Offset: 0x000E58D8
		[CallerCount(50)]
		[CachedScanResults(RefRangeStart = 1305790, RefRangeEnd = 1305840, XrefRangeStart = 1305788, XrefRangeEnd = 1305790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder AppendLine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_AppendLine_Public_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002870 RID: 10352 RVA: 0x000E7730 File Offset: 0x000E5930
		[CallerCount(138)]
		[CachedScanResults(RefRangeStart = 1305843, RefRangeEnd = 1305981, XrefRangeStart = 1305840, XrefRangeEnd = 1305843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder AppendLine(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_AppendLine_Public_StringBuilder_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x06002871 RID: 10353 RVA: 0x000E77A0 File Offset: 0x000E59A0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1305986, RefRangeEnd = 1305992, XrefRangeStart = 1305981, XrefRangeEnd = 1305986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(int sourceIndex, Span<char> destination, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sourceIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_CopyTo_Public_Void_Int32_Span_1_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002872 RID: 10354 RVA: 0x000E7824 File Offset: 0x000E5A24
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1306005, RefRangeEnd = 1306014, XrefRangeStart = 1305992, XrefRangeEnd = 1306005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Remove(int startIndex, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Remove_Public_StringBuilder_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002873 RID: 10355 RVA: 0x000E78A0 File Offset: 0x000E5AA0
		[CallerCount(457)]
		[CachedScanResults(RefRangeStart = 1306015, RefRangeEnd = 1306472, XrefRangeStart = 1306014, XrefRangeEnd = 1306015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(char value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x06002874 RID: 10356 RVA: 0x000E7908 File Offset: 0x000E5B08
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1306475, RefRangeEnd = 1306478, XrefRangeStart = 1306472, XrefRangeEnd = 1306475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(byte value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x000E7970 File Offset: 0x000E5B70
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 1306481, RefRangeEnd = 1306502, XrefRangeStart = 1306478, XrefRangeEnd = 1306481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x06002876 RID: 10358 RVA: 0x000E79D8 File Offset: 0x000E5BD8
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 1306505, RefRangeEnd = 1306531, XrefRangeStart = 1306502, XrefRangeEnd = 1306505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x000E7A40 File Offset: 0x000E5C40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1306534, RefRangeEnd = 1306535, XrefRangeStart = 1306531, XrefRangeEnd = 1306534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(uint value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x06002878 RID: 10360 RVA: 0x000E7AA8 File Offset: 0x000E5CA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1306541, RefRangeEnd = 1306542, XrefRangeStart = 1306535, XrefRangeEnd = 1306541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder AppendSpanFormattable<T>(T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StringBuilder.MethodInfoStoreGeneric_AppendSpanFormattable_Private_StringBuilder_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr4) : null;
			}
		}

		// Token: 0x06002879 RID: 10361 RVA: 0x000E7B54 File Offset: 0x000E5D54
		[CallerCount(35)]
		[CachedScanResults(RefRangeStart = 1306542, RefRangeEnd = 1306577, XrefRangeStart = 1306542, XrefRangeEnd = 1306542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x000E7BC4 File Offset: 0x000E5DC4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1306578, RefRangeEnd = 1306589, XrefRangeStart = 1306577, XrefRangeEnd = 1306578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(Il2CppStructArray<char> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Il2CppStructArray_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x000E7C34 File Offset: 0x000E5E34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1306594, RefRangeEnd = 1306596, XrefRangeStart = 1306589, XrefRangeEnd = 1306594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(ReadOnlySpan<char> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_ReadOnlySpan_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x000E7CA8 File Offset: 0x000E5EA8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1306598, RefRangeEnd = 1306606, XrefRangeStart = 1306596, XrefRangeEnd = 1306598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Insert(int index, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Insert_Public_StringBuilder_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x0600287D RID: 10365 RVA: 0x000E7D28 File Offset: 0x000E5F28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1306607, RefRangeEnd = 1306609, XrefRangeStart = 1306606, XrefRangeEnd = 1306607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Insert(int index, char value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Insert_Public_StringBuilder_Int32_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x0600287E RID: 10366 RVA: 0x000E7DA4 File Offset: 0x000E5FA4
		[CallerCount(39)]
		[CachedScanResults(RefRangeStart = 1306611, RefRangeEnd = 1306650, XrefRangeStart = 1306609, XrefRangeEnd = 1306611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder AppendFormat(string format, Object arg0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x000E7E2C File Offset: 0x000E602C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1306652, RefRangeEnd = 1306664, XrefRangeStart = 1306650, XrefRangeEnd = 1306652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder AppendFormat(string format, Object arg0, Object arg1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_String_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x000E7ECC File Offset: 0x000E60CC
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1306666, RefRangeEnd = 1306680, XrefRangeStart = 1306664, XrefRangeEnd = 1306666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder AppendFormat(string format, Object arg0, Object arg1, Object arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_String_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002881 RID: 10369 RVA: 0x000E7F84 File Offset: 0x000E6184
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 1306682, RefRangeEnd = 1306702, XrefRangeStart = 1306680, XrefRangeEnd = 1306682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder AppendFormat(string format, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002882 RID: 10370 RVA: 0x000E8020 File Offset: 0x000E6220
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1306704, RefRangeEnd = 1306710, XrefRangeStart = 1306702, XrefRangeEnd = 1306704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder AppendFormat(IFormatProvider provider, string format, Object arg0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_IFormatProvider_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x000E80C0 File Offset: 0x000E62C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1306712, RefRangeEnd = 1306713, XrefRangeStart = 1306710, XrefRangeEnd = 1306712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder AppendFormat(IFormatProvider provider, string format, Object arg0, Object arg1, Object arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_IFormatProvider_String_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x000E8190 File Offset: 0x000E6390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1306713, XrefRangeEnd = 1306720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FormatError()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_FormatError_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x000E81C4 File Offset: 0x000E63C4
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1306800, RefRangeEnd = 1306816, XrefRangeStart = 1306720, XrefRangeEnd = 1306800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder AppendFormatHelper(IFormatProvider provider, string format, ParamsArray args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(args));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_AppendFormatHelper_Internal_StringBuilder_IFormatProvider_String_ParamsArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x000E8268 File Offset: 0x000E6468
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1306817, RefRangeEnd = 1306822, XrefRangeStart = 1306816, XrefRangeEnd = 1306817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Replace(string oldValue, string newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(oldValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Replace_Public_StringBuilder_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x000E82F0 File Offset: 0x000E64F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1306838, RefRangeEnd = 1306839, XrefRangeStart = 1306822, XrefRangeEnd = 1306838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Replace(string oldValue, string newValue, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(oldValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Replace_Public_StringBuilder_String_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x000E839C File Offset: 0x000E659C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1306842, RefRangeEnd = 1306852, XrefRangeStart = 1306839, XrefRangeEnd = 1306842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder Append(char* value, int valueCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_ptr_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x000E841C File Offset: 0x000E661C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1306883, RefRangeEnd = 1306885, XrefRangeStart = 1306852, XrefRangeEnd = 1306883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Insert(int index, char* value, int valueCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Insert_Private_Void_Int32_ptr_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x000E849C File Offset: 0x000E669C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1306892, RefRangeEnd = 1306893, XrefRangeStart = 1306885, XrefRangeEnd = 1306892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReplaceAllInChunk(Il2CppStructArray<int> replacements, int replacementsCount, StringBuilder sourceChunk, int removeCount, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(replacements);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref replacementsCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceChunk);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref removeCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_ReplaceAllInChunk_Private_Void_Il2CppStructArray_1_Int32_Int32_StringBuilder_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x000E854C File Offset: 0x000E674C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1306893, XrefRangeEnd = 1306896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartsWith(StringBuilder chunk, int indexInChunk, int count, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexInChunk;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_StartsWith_Private_Boolean_StringBuilder_Int32_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x000E85F4 File Offset: 0x000E67F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1306904, RefRangeEnd = 1306906, XrefRangeStart = 1306896, XrefRangeEnd = 1306904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReplaceInPlaceAtChunk(ref StringBuilder chunk, ref int indexInChunk, char* value, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexInChunk;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_ReplaceInPlaceAtChunk_Private_Void_byref_StringBuilder_byref_Int32_ptr_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			chunk = ((intPtr4 == 0) ? null : new StringBuilder(intPtr4));
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x000E86AC File Offset: 0x000E68AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1306907, RefRangeEnd = 1306910, XrefRangeStart = 1306906, XrefRangeEnd = 1306907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThreadSafeCopy(char* sourcePtr, Il2CppStructArray<char> destination, int destinationIndex, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourcePtr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destinationIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_ThreadSafeCopy_Private_Static_Void_ptr_Char_Il2CppStructArray_1_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600288E RID: 10382 RVA: 0x000E8734 File Offset: 0x000E6934
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1306915, RefRangeEnd = 1306918, XrefRangeStart = 1306910, XrefRangeEnd = 1306915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThreadSafeCopy(Il2CppStructArray<char> source, int sourceIndex, Span<char> destination, int destinationIndex, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destinationIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_ThreadSafeCopy_Private_Static_Void_Il2CppStructArray_1_Char_Int32_Span_1_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600288F RID: 10383 RVA: 0x000E87D4 File Offset: 0x000E69D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1306918, XrefRangeEnd = 1306919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder FindChunkForIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_FindChunkForIndex_Private_StringBuilder_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06002890 RID: 10384 RVA: 0x000E883C File Offset: 0x000E6A3C
		public unsafe Span<char> RemainingCurrentChunk
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1306919, XrefRangeEnd = 1306922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_get_RemainingCurrentChunk_Private_get_Span_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Span<char>(intPtr);
			}
		}

		// Token: 0x06002891 RID: 10385 RVA: 0x000E8888 File Offset: 0x000E6A88
		[CallerCount(0)]
		public unsafe StringBuilder Next(StringBuilder chunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Next_Private_StringBuilder_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x06002892 RID: 10386 RVA: 0x000E88F8 File Offset: 0x000E6AF8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1306954, RefRangeEnd = 1306957, XrefRangeStart = 1306922, XrefRangeEnd = 1306954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExpandByABlock(int minBlockCharCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minBlockCharCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_ExpandByABlock_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002893 RID: 10387 RVA: 0x000E894C File Offset: 0x000E6B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1306957, XrefRangeEnd = 1306960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder(StringBuilder from)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(from);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr__ctor_Private_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002894 RID: 10388 RVA: 0x000E89B0 File Offset: 0x000E6BB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1306965, RefRangeEnd = 1306966, XrefRangeStart = 1306960, XrefRangeEnd = 1306965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MakeRoom(int index, int count, out StringBuilder chunk, out int indexInChunk, bool doNotMoveFollowingChars)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexInChunk;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref doNotMoveFollowingChars;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_MakeRoom_Private_Void_Int32_Int32_byref_StringBuilder_byref_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			chunk = ((intPtr4 == 0) ? null : new StringBuilder(intPtr4));
		}

		// Token: 0x06002895 RID: 10389 RVA: 0x000E8A70 File Offset: 0x000E6C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1306966, XrefRangeEnd = 1306972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder(int size, int maxCapacity, StringBuilder previousBlock)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxCapacity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(previousBlock);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr__ctor_Private_Void_Int32_Int32_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002896 RID: 10390 RVA: 0x000E8AF8 File Offset: 0x000E6CF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1306984, RefRangeEnd = 1306985, XrefRangeStart = 1306972, XrefRangeEnd = 1306984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(int startIndex, int count, out StringBuilder chunk, out int indexInChunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexInChunk;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StringBuilder.NativeMethodInfoPtr_Remove_Private_Void_Int32_Int32_byref_StringBuilder_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			chunk = ((intPtr4 == 0) ? null : new StringBuilder(intPtr4));
		}

		// Token: 0x06002897 RID: 10391 RVA: 0x000E8BA2 File Offset: 0x000E6DA2
		public StringBuilder AppendFormat(string format, params Object[] args)
		{
			return this.AppendFormat(format, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x000E8BB8 File Offset: 0x000E6DB8
		// Note: this type is marked as 'beforefieldinit'.
		static StringBuilder()
		{
			Il2CppClassPointerStore<StringBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Text", "StringBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr);
			StringBuilder.NativeFieldInfoPtr_m_ChunkChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "m_ChunkChars");
			StringBuilder.NativeFieldInfoPtr_m_ChunkPrevious = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "m_ChunkPrevious");
			StringBuilder.NativeFieldInfoPtr_m_ChunkLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "m_ChunkLength");
			StringBuilder.NativeFieldInfoPtr_m_ChunkOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "m_ChunkOffset");
			StringBuilder.NativeFieldInfoPtr_m_MaxCapacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "m_MaxCapacity");
			StringBuilder.NativeFieldInfoPtr_DefaultCapacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "DefaultCapacity");
			StringBuilder.NativeFieldInfoPtr_CapacityField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "CapacityField");
			StringBuilder.NativeFieldInfoPtr_MaxCapacityField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "MaxCapacityField");
			StringBuilder.NativeFieldInfoPtr_StringValueField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "StringValueField");
			StringBuilder.NativeFieldInfoPtr_ThreadIDField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "ThreadIDField");
			StringBuilder.NativeFieldInfoPtr_MaxChunkSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "MaxChunkSize");
			StringBuilder.NativeFieldInfoPtr_IndexLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "IndexLimit");
			StringBuilder.NativeFieldInfoPtr_WidthLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, "WidthLimit");
			StringBuilder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669122);
			StringBuilder.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669123);
			StringBuilder.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669124);
			StringBuilder.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669125);
			StringBuilder.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669126);
			StringBuilder.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669127);
			StringBuilder.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669128);
			StringBuilder.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669129);
			StringBuilder.NativeMethodInfoPtr_get_Capacity_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669130);
			StringBuilder.NativeMethodInfoPtr_get_MaxCapacity_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669131);
			StringBuilder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669132);
			StringBuilder.NativeMethodInfoPtr_ToString_Public_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669133);
			StringBuilder.NativeMethodInfoPtr_Clear_Public_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669134);
			StringBuilder.NativeMethodInfoPtr_get_Length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669135);
			StringBuilder.NativeMethodInfoPtr_set_Length_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669136);
			StringBuilder.NativeMethodInfoPtr_get_Chars_Public_get_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669137);
			StringBuilder.NativeMethodInfoPtr_set_Chars_Public_set_Void_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669138);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669139);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669140);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669141);
			StringBuilder.NativeMethodInfoPtr_AppendHelper_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669142);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669143);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669144);
			StringBuilder.NativeMethodInfoPtr_AppendCore_Private_StringBuilder_StringBuilder_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669145);
			StringBuilder.NativeMethodInfoPtr_AppendLine_Public_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669146);
			StringBuilder.NativeMethodInfoPtr_AppendLine_Public_StringBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669147);
			StringBuilder.NativeMethodInfoPtr_CopyTo_Public_Void_Int32_Span_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669148);
			StringBuilder.NativeMethodInfoPtr_Remove_Public_StringBuilder_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669149);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669150);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669151);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669152);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669153);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669154);
			StringBuilder.NativeMethodInfoPtr_AppendSpanFormattable_Private_StringBuilder_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669155);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669156);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669157);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669158);
			StringBuilder.NativeMethodInfoPtr_Insert_Public_StringBuilder_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669159);
			StringBuilder.NativeMethodInfoPtr_Insert_Public_StringBuilder_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669160);
			StringBuilder.NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669161);
			StringBuilder.NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_String_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669162);
			StringBuilder.NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_String_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669163);
			StringBuilder.NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669164);
			StringBuilder.NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_IFormatProvider_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669165);
			StringBuilder.NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_IFormatProvider_String_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669166);
			StringBuilder.NativeMethodInfoPtr_FormatError_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669167);
			StringBuilder.NativeMethodInfoPtr_AppendFormatHelper_Internal_StringBuilder_IFormatProvider_String_ParamsArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669168);
			StringBuilder.NativeMethodInfoPtr_Replace_Public_StringBuilder_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669169);
			StringBuilder.NativeMethodInfoPtr_Replace_Public_StringBuilder_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669170);
			StringBuilder.NativeMethodInfoPtr_Append_Public_StringBuilder_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669171);
			StringBuilder.NativeMethodInfoPtr_Insert_Private_Void_Int32_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669172);
			StringBuilder.NativeMethodInfoPtr_ReplaceAllInChunk_Private_Void_Il2CppStructArray_1_Int32_Int32_StringBuilder_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669173);
			StringBuilder.NativeMethodInfoPtr_StartsWith_Private_Boolean_StringBuilder_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669174);
			StringBuilder.NativeMethodInfoPtr_ReplaceInPlaceAtChunk_Private_Void_byref_StringBuilder_byref_Int32_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669175);
			StringBuilder.NativeMethodInfoPtr_ThreadSafeCopy_Private_Static_Void_ptr_Char_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669176);
			StringBuilder.NativeMethodInfoPtr_ThreadSafeCopy_Private_Static_Void_Il2CppStructArray_1_Char_Int32_Span_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669177);
			StringBuilder.NativeMethodInfoPtr_FindChunkForIndex_Private_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669178);
			StringBuilder.NativeMethodInfoPtr_get_RemainingCurrentChunk_Private_get_Span_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669179);
			StringBuilder.NativeMethodInfoPtr_Next_Private_StringBuilder_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669180);
			StringBuilder.NativeMethodInfoPtr_ExpandByABlock_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669181);
			StringBuilder.NativeMethodInfoPtr__ctor_Private_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669182);
			StringBuilder.NativeMethodInfoPtr_MakeRoom_Private_Void_Int32_Int32_byref_StringBuilder_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669183);
			StringBuilder.NativeMethodInfoPtr__ctor_Private_Void_Int32_Int32_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669184);
			StringBuilder.NativeMethodInfoPtr_Remove_Private_Void_Int32_Int32_byref_StringBuilder_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringBuilder>.NativeClassPtr, 100669185);
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x0000215C File Offset: 0x0000035C
		public StringBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x0600289A RID: 10394 RVA: 0x000E91EC File Offset: 0x000E73EC
		// (set) Token: 0x0600289B RID: 10395 RVA: 0x000E9220 File Offset: 0x000E7420
		public unsafe Il2CppStructArray<char> m_ChunkChars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringBuilder.NativeFieldInfoPtr_m_ChunkChars);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringBuilder.NativeFieldInfoPtr_m_ChunkChars), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x0600289C RID: 10396 RVA: 0x000E9248 File Offset: 0x000E7448
		// (set) Token: 0x0600289D RID: 10397 RVA: 0x000E927C File Offset: 0x000E747C
		public unsafe StringBuilder m_ChunkPrevious
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringBuilder.NativeFieldInfoPtr_m_ChunkPrevious);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringBuilder.NativeFieldInfoPtr_m_ChunkPrevious), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x0600289E RID: 10398 RVA: 0x000E92A4 File Offset: 0x000E74A4
		// (set) Token: 0x0600289F RID: 10399 RVA: 0x000E92CC File Offset: 0x000E74CC
		public unsafe int m_ChunkLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringBuilder.NativeFieldInfoPtr_m_ChunkLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringBuilder.NativeFieldInfoPtr_m_ChunkLength)) = value;
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060028A0 RID: 10400 RVA: 0x000E92F0 File Offset: 0x000E74F0
		// (set) Token: 0x060028A1 RID: 10401 RVA: 0x000E9318 File Offset: 0x000E7518
		public unsafe int m_ChunkOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringBuilder.NativeFieldInfoPtr_m_ChunkOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringBuilder.NativeFieldInfoPtr_m_ChunkOffset)) = value;
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x060028A2 RID: 10402 RVA: 0x000E933C File Offset: 0x000E753C
		// (set) Token: 0x060028A3 RID: 10403 RVA: 0x000E9364 File Offset: 0x000E7564
		public unsafe int m_MaxCapacity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringBuilder.NativeFieldInfoPtr_m_MaxCapacity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringBuilder.NativeFieldInfoPtr_m_MaxCapacity)) = value;
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x060028A4 RID: 10404 RVA: 0x000E9388 File Offset: 0x000E7588
		// (set) Token: 0x060028A5 RID: 10405 RVA: 0x000E93A6 File Offset: 0x000E75A6
		public unsafe static int DefaultCapacity
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(StringBuilder.NativeFieldInfoPtr_DefaultCapacity, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringBuilder.NativeFieldInfoPtr_DefaultCapacity, (void*)(&value));
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x060028A6 RID: 10406 RVA: 0x000E93B8 File Offset: 0x000E75B8
		// (set) Token: 0x060028A7 RID: 10407 RVA: 0x000E93D8 File Offset: 0x000E75D8
		public unsafe static string CapacityField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StringBuilder.NativeFieldInfoPtr_CapacityField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringBuilder.NativeFieldInfoPtr_CapacityField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x060028A8 RID: 10408 RVA: 0x000E93F0 File Offset: 0x000E75F0
		// (set) Token: 0x060028A9 RID: 10409 RVA: 0x000E9410 File Offset: 0x000E7610
		public unsafe static string MaxCapacityField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StringBuilder.NativeFieldInfoPtr_MaxCapacityField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringBuilder.NativeFieldInfoPtr_MaxCapacityField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x060028AA RID: 10410 RVA: 0x000E9428 File Offset: 0x000E7628
		// (set) Token: 0x060028AB RID: 10411 RVA: 0x000E9448 File Offset: 0x000E7648
		public unsafe static string StringValueField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StringBuilder.NativeFieldInfoPtr_StringValueField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringBuilder.NativeFieldInfoPtr_StringValueField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x060028AC RID: 10412 RVA: 0x000E9460 File Offset: 0x000E7660
		// (set) Token: 0x060028AD RID: 10413 RVA: 0x000E9480 File Offset: 0x000E7680
		public unsafe static string ThreadIDField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StringBuilder.NativeFieldInfoPtr_ThreadIDField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringBuilder.NativeFieldInfoPtr_ThreadIDField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x060028AE RID: 10414 RVA: 0x000E9498 File Offset: 0x000E7698
		// (set) Token: 0x060028AF RID: 10415 RVA: 0x000E94B6 File Offset: 0x000E76B6
		public unsafe static int MaxChunkSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(StringBuilder.NativeFieldInfoPtr_MaxChunkSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringBuilder.NativeFieldInfoPtr_MaxChunkSize, (void*)(&value));
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x060028B0 RID: 10416 RVA: 0x000E94C8 File Offset: 0x000E76C8
		// (set) Token: 0x060028B1 RID: 10417 RVA: 0x000E94E6 File Offset: 0x000E76E6
		public unsafe static int IndexLimit
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(StringBuilder.NativeFieldInfoPtr_IndexLimit, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringBuilder.NativeFieldInfoPtr_IndexLimit, (void*)(&value));
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x060028B2 RID: 10418 RVA: 0x000E94F8 File Offset: 0x000E76F8
		// (set) Token: 0x060028B3 RID: 10419 RVA: 0x000E9516 File Offset: 0x000E7716
		public unsafe static int WidthLimit
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(StringBuilder.NativeFieldInfoPtr_WidthLimit, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringBuilder.NativeFieldInfoPtr_WidthLimit, (void*)(&value));
			}
		}

		// Token: 0x04002473 RID: 9331
		private static readonly IntPtr NativeFieldInfoPtr_m_ChunkChars;

		// Token: 0x04002474 RID: 9332
		private static readonly IntPtr NativeFieldInfoPtr_m_ChunkPrevious;

		// Token: 0x04002475 RID: 9333
		private static readonly IntPtr NativeFieldInfoPtr_m_ChunkLength;

		// Token: 0x04002476 RID: 9334
		private static readonly IntPtr NativeFieldInfoPtr_m_ChunkOffset;

		// Token: 0x04002477 RID: 9335
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxCapacity;

		// Token: 0x04002478 RID: 9336
		private static readonly IntPtr NativeFieldInfoPtr_DefaultCapacity;

		// Token: 0x04002479 RID: 9337
		private static readonly IntPtr NativeFieldInfoPtr_CapacityField;

		// Token: 0x0400247A RID: 9338
		private static readonly IntPtr NativeFieldInfoPtr_MaxCapacityField;

		// Token: 0x0400247B RID: 9339
		private static readonly IntPtr NativeFieldInfoPtr_StringValueField;

		// Token: 0x0400247C RID: 9340
		private static readonly IntPtr NativeFieldInfoPtr_ThreadIDField;

		// Token: 0x0400247D RID: 9341
		private static readonly IntPtr NativeFieldInfoPtr_MaxChunkSize;

		// Token: 0x0400247E RID: 9342
		private static readonly IntPtr NativeFieldInfoPtr_IndexLimit;

		// Token: 0x0400247F RID: 9343
		private static readonly IntPtr NativeFieldInfoPtr_WidthLimit;

		// Token: 0x04002480 RID: 9344
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002481 RID: 9345
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04002482 RID: 9346
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04002483 RID: 9347
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

		// Token: 0x04002484 RID: 9348
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_0;

		// Token: 0x04002485 RID: 9349
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x04002486 RID: 9350
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002487 RID: 9351
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002488 RID: 9352
		private static readonly IntPtr NativeMethodInfoPtr_get_Capacity_Public_get_Int32_0;

		// Token: 0x04002489 RID: 9353
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxCapacity_Public_get_Int32_0;

		// Token: 0x0400248A RID: 9354
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400248B RID: 9355
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_Int32_Int32_0;

		// Token: 0x0400248C RID: 9356
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_StringBuilder_0;

		// Token: 0x0400248D RID: 9357
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Int32_0;

		// Token: 0x0400248E RID: 9358
		private static readonly IntPtr NativeMethodInfoPtr_set_Length_Public_set_Void_Int32_0;

		// Token: 0x0400248F RID: 9359
		private static readonly IntPtr NativeMethodInfoPtr_get_Chars_Public_get_Char_Int32_0;

		// Token: 0x04002490 RID: 9360
		private static readonly IntPtr NativeMethodInfoPtr_set_Chars_Public_set_Void_Int32_Char_0;

		// Token: 0x04002491 RID: 9361
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_Char_Int32_0;

		// Token: 0x04002492 RID: 9362
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04002493 RID: 9363
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_String_0;

		// Token: 0x04002494 RID: 9364
		private static readonly IntPtr NativeMethodInfoPtr_AppendHelper_Private_Void_String_0;

		// Token: 0x04002495 RID: 9365
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_String_Int32_Int32_0;

		// Token: 0x04002496 RID: 9366
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_StringBuilder_0;

		// Token: 0x04002497 RID: 9367
		private static readonly IntPtr NativeMethodInfoPtr_AppendCore_Private_StringBuilder_StringBuilder_Int32_Int32_0;

		// Token: 0x04002498 RID: 9368
		private static readonly IntPtr NativeMethodInfoPtr_AppendLine_Public_StringBuilder_0;

		// Token: 0x04002499 RID: 9369
		private static readonly IntPtr NativeMethodInfoPtr_AppendLine_Public_StringBuilder_String_0;

		// Token: 0x0400249A RID: 9370
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Int32_Span_1_Char_Int32_0;

		// Token: 0x0400249B RID: 9371
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_StringBuilder_Int32_Int32_0;

		// Token: 0x0400249C RID: 9372
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_Char_0;

		// Token: 0x0400249D RID: 9373
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_Byte_0;

		// Token: 0x0400249E RID: 9374
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_Int32_0;

		// Token: 0x0400249F RID: 9375
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_Single_0;

		// Token: 0x040024A0 RID: 9376
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_UInt32_0;

		// Token: 0x040024A1 RID: 9377
		private static readonly IntPtr NativeMethodInfoPtr_AppendSpanFormattable_Private_StringBuilder_T_0;

		// Token: 0x040024A2 RID: 9378
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_Object_0;

		// Token: 0x040024A3 RID: 9379
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_Il2CppStructArray_1_Char_0;

		// Token: 0x040024A4 RID: 9380
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_ReadOnlySpan_1_Char_0;

		// Token: 0x040024A5 RID: 9381
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_StringBuilder_Int32_String_0;

		// Token: 0x040024A6 RID: 9382
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_StringBuilder_Int32_Char_0;

		// Token: 0x040024A7 RID: 9383
		private static readonly IntPtr NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_String_Object_0;

		// Token: 0x040024A8 RID: 9384
		private static readonly IntPtr NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_String_Object_Object_0;

		// Token: 0x040024A9 RID: 9385
		private static readonly IntPtr NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_String_Object_Object_Object_0;

		// Token: 0x040024AA RID: 9386
		private static readonly IntPtr NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040024AB RID: 9387
		private static readonly IntPtr NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_IFormatProvider_String_Object_0;

		// Token: 0x040024AC RID: 9388
		private static readonly IntPtr NativeMethodInfoPtr_AppendFormat_Public_StringBuilder_IFormatProvider_String_Object_Object_Object_0;

		// Token: 0x040024AD RID: 9389
		private static readonly IntPtr NativeMethodInfoPtr_FormatError_Private_Static_Void_0;

		// Token: 0x040024AE RID: 9390
		private static readonly IntPtr NativeMethodInfoPtr_AppendFormatHelper_Internal_StringBuilder_IFormatProvider_String_ParamsArray_0;

		// Token: 0x040024AF RID: 9391
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_StringBuilder_String_String_0;

		// Token: 0x040024B0 RID: 9392
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_StringBuilder_String_String_Int32_Int32_0;

		// Token: 0x040024B1 RID: 9393
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_StringBuilder_ptr_Char_Int32_0;

		// Token: 0x040024B2 RID: 9394
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Private_Void_Int32_ptr_Char_Int32_0;

		// Token: 0x040024B3 RID: 9395
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceAllInChunk_Private_Void_Il2CppStructArray_1_Int32_Int32_StringBuilder_Int32_String_0;

		// Token: 0x040024B4 RID: 9396
		private static readonly IntPtr NativeMethodInfoPtr_StartsWith_Private_Boolean_StringBuilder_Int32_Int32_String_0;

		// Token: 0x040024B5 RID: 9397
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceInPlaceAtChunk_Private_Void_byref_StringBuilder_byref_Int32_ptr_Char_Int32_0;

		// Token: 0x040024B6 RID: 9398
		private static readonly IntPtr NativeMethodInfoPtr_ThreadSafeCopy_Private_Static_Void_ptr_Char_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x040024B7 RID: 9399
		private static readonly IntPtr NativeMethodInfoPtr_ThreadSafeCopy_Private_Static_Void_Il2CppStructArray_1_Char_Int32_Span_1_Char_Int32_Int32_0;

		// Token: 0x040024B8 RID: 9400
		private static readonly IntPtr NativeMethodInfoPtr_FindChunkForIndex_Private_StringBuilder_Int32_0;

		// Token: 0x040024B9 RID: 9401
		private static readonly IntPtr NativeMethodInfoPtr_get_RemainingCurrentChunk_Private_get_Span_1_Char_0;

		// Token: 0x040024BA RID: 9402
		private static readonly IntPtr NativeMethodInfoPtr_Next_Private_StringBuilder_StringBuilder_0;

		// Token: 0x040024BB RID: 9403
		private static readonly IntPtr NativeMethodInfoPtr_ExpandByABlock_Private_Void_Int32_0;

		// Token: 0x040024BC RID: 9404
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_StringBuilder_0;

		// Token: 0x040024BD RID: 9405
		private static readonly IntPtr NativeMethodInfoPtr_MakeRoom_Private_Void_Int32_Int32_byref_StringBuilder_byref_Int32_Boolean_0;

		// Token: 0x040024BE RID: 9406
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Int32_Int32_StringBuilder_0;

		// Token: 0x040024BF RID: 9407
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Private_Void_Int32_Int32_byref_StringBuilder_byref_Int32_0;

		// Token: 0x0200035B RID: 859
		private sealed class MethodInfoStoreGeneric_AppendSpanFormattable_Private_StringBuilder_T_0<T>
		{
			// Token: 0x040024C0 RID: 9408
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(StringBuilder.NativeMethodInfoPtr_AppendSpanFormattable_Private_StringBuilder_T_0, Il2CppClassPointerStore<StringBuilder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
