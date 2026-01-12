using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Text;

namespace Newtonsoft.Json
{
	// Token: 0x02000024 RID: 36
	public sealed class JsonPosition : ValueType
	{
		// Token: 0x060000BE RID: 190 RVA: 0x00005474 File Offset: 0x00003674
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 878566, RefRangeEnd = 878568, XrefRangeStart = 878561, XrefRangeEnd = 878566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonPosition(JsonContainerType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPosition.NativeMethodInfoPtr__ctor_Public_Void_JsonContainerType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000054D8 File Offset: 0x000036D8
		[CallerCount(0)]
		public unsafe int CalculateLength()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPosition.NativeMethodInfoPtr_CalculateLength_Internal_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005530 File Offset: 0x00003730
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 878580, RefRangeEnd = 878582, XrefRangeStart = 878568, XrefRangeEnd = 878580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteTo(StringBuilder sb, ref StringWriter writer, ref Il2CppStructArray<char> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JsonPosition.NativeMethodInfoPtr_WriteTo_Internal_Void_StringBuilder_byref_StringWriter_byref_Il2CppStructArray_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			writer = ((intPtr4 == 0) ? null : new StringWriter(intPtr4));
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000055E0 File Offset: 0x000037E0
		[CallerCount(0)]
		public unsafe static bool TypeHasIndex(JsonContainerType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPosition.NativeMethodInfoPtr_TypeHasIndex_Internal_Static_Boolean_JsonContainerType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00005634 File Offset: 0x00003834
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 878622, RefRangeEnd = 878626, XrefRangeStart = 878582, XrefRangeEnd = 878622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string BuildPath(List<JsonPosition> positions, Nullable<JsonPosition> currentPosition)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(positions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(currentPosition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPosition.NativeMethodInfoPtr_BuildPath_Internal_Static_String_List_1_JsonPosition_Nullable_1_JsonPosition_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000056A0 File Offset: 0x000038A0
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 878665, RefRangeEnd = 878703, XrefRangeStart = 878626, XrefRangeEnd = 878665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatMessage(IJsonLineInfo lineInfo, string path, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lineInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonPosition.NativeMethodInfoPtr_FormatMessage_Internal_Static_String_IJsonLineInfo_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00005724 File Offset: 0x00003924
		// Note: this type is marked as 'beforefieldinit'.
		static JsonPosition()
		{
			Il2CppClassPointerStore<JsonPosition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonPosition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr);
			JsonPosition.NativeFieldInfoPtr_SpecialCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, "SpecialCharacters");
			JsonPosition.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, "Type");
			JsonPosition.NativeFieldInfoPtr_Position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, "Position");
			JsonPosition.NativeFieldInfoPtr_PropertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, "PropertyName");
			JsonPosition.NativeFieldInfoPtr_HasIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, "HasIndex");
			JsonPosition.NativeMethodInfoPtr__ctor_Public_Void_JsonContainerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, 100663369);
			JsonPosition.NativeMethodInfoPtr_CalculateLength_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, 100663370);
			JsonPosition.NativeMethodInfoPtr_WriteTo_Internal_Void_StringBuilder_byref_StringWriter_byref_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, 100663371);
			JsonPosition.NativeMethodInfoPtr_TypeHasIndex_Internal_Static_Boolean_JsonContainerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, 100663372);
			JsonPosition.NativeMethodInfoPtr_BuildPath_Internal_Static_String_List_1_JsonPosition_Nullable_1_JsonPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, 100663373);
			JsonPosition.NativeMethodInfoPtr_FormatMessage_Internal_Static_String_IJsonLineInfo_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, 100663374);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005830 File Offset: 0x00003A30
		public JsonPosition(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005839 File Offset: 0x00003A39
		public JsonPosition()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr))
		{
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x0000584C File Offset: 0x00003A4C
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00005877 File Offset: 0x00003A77
		public unsafe static Il2CppStructArray<char> SpecialCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonPosition.NativeFieldInfoPtr_SpecialCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonPosition.NativeFieldInfoPtr_SpecialCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x0000588C File Offset: 0x00003A8C
		// (set) Token: 0x060000CA RID: 202 RVA: 0x000058B4 File Offset: 0x00003AB4
		public unsafe JsonContainerType Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPosition.NativeFieldInfoPtr_Type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPosition.NativeFieldInfoPtr_Type)) = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000058D8 File Offset: 0x00003AD8
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00005900 File Offset: 0x00003B00
		public unsafe int Position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPosition.NativeFieldInfoPtr_Position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPosition.NativeFieldInfoPtr_Position)) = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00005924 File Offset: 0x00003B24
		// (set) Token: 0x060000CE RID: 206 RVA: 0x0000594D File Offset: 0x00003B4D
		public unsafe string PropertyName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPosition.NativeFieldInfoPtr_PropertyName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPosition.NativeFieldInfoPtr_PropertyName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00005974 File Offset: 0x00003B74
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x0000599C File Offset: 0x00003B9C
		public unsafe bool HasIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPosition.NativeFieldInfoPtr_HasIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonPosition.NativeFieldInfoPtr_HasIndex)) = value;
			}
		}

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeFieldInfoPtr_SpecialCharacters;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeFieldInfoPtr_Type;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeFieldInfoPtr_Position;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeFieldInfoPtr_PropertyName;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeFieldInfoPtr_HasIndex;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_JsonContainerType_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_CalculateLength_Internal_Int32_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_WriteTo_Internal_Void_StringBuilder_byref_StringWriter_byref_Il2CppStructArray_1_Char_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_TypeHasIndex_Internal_Static_Boolean_JsonContainerType_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_BuildPath_Internal_Static_String_List_1_JsonPosition_Nullable_1_JsonPosition_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_FormatMessage_Internal_Static_String_IJsonLineInfo_String_String_0;
	}
}
