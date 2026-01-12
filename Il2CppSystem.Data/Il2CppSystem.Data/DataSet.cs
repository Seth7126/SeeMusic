using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.Globalization;
using Il2CppSystem.Runtime.Serialization;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public class DataSet : MarshalByValueComponent
	{
		// Token: 0x060004DC RID: 1244 RVA: 0x0001EC90 File Offset: 0x0001CE90
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 685509, RefRangeEnd = 685516, XrefRangeStart = 685430, XrefRangeEnd = 685509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataSet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataSet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0001ECDC File Offset: 0x0001CEDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685518, RefRangeEnd = 685519, XrefRangeStart = 685516, XrefRangeEnd = 685518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataSet(string dataSetName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataSet>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(dataSetName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x0001ED40 File Offset: 0x0001CF40
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x0001ED90 File Offset: 0x0001CF90
		public unsafe SerializationFormat RemotingFormat
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_get_RemotingFormat_Public_get_SerializationFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 685522, RefRangeEnd = 685525, XrefRangeStart = 685519, XrefRangeEnd = 685522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_set_RemotingFormat_Public_set_Void_SerializationFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x0001EDE4 File Offset: 0x0001CFE4
		public unsafe virtual SchemaSerializationMode SchemaSerializationMode
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataSet.NativeMethodInfoPtr_get_SchemaSerializationMode_Public_Virtual_New_get_SchemaSerializationMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001EE40 File Offset: 0x0001D040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685525, XrefRangeEnd = 685526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataSet(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataSet>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0001EEC0 File Offset: 0x0001D0C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685548, RefRangeEnd = 685549, XrefRangeStart = 685526, XrefRangeEnd = 685548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataSet(SerializationInfo info, StreamingContext context, bool ConstructSchema)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataSet>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ConstructSchema;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001EF54 File Offset: 0x0001D154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685549, XrefRangeEnd = 685550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo info, StreamingContext context)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataSet.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001EFD8 File Offset: 0x0001D1D8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitializeDerivedDataSet()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataSet.NativeMethodInfoPtr_InitializeDerivedDataSet_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001F028 File Offset: 0x0001D228
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685604, RefRangeEnd = 685605, XrefRangeStart = 685550, XrefRangeEnd = 685604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SerializeDataSet(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref remotingFormat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_SerializeDataSet_Private_Void_SerializationInfo_StreamingContext_SerializationFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0001F0B4 File Offset: 0x0001D2B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685605, XrefRangeEnd = 685607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeDataSet(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat, SchemaSerializationMode schemaSerializationMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref remotingFormat;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref schemaSerializationMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_DeserializeDataSet_Internal_Void_SerializationInfo_StreamingContext_SerializationFormat_SchemaSerializationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001F150 File Offset: 0x0001D350
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 685637, RefRangeEnd = 685639, XrefRangeStart = 685607, XrefRangeEnd = 685637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeDataSetSchema(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat, SchemaSerializationMode schemaSerializationMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref remotingFormat;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref schemaSerializationMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_DeserializeDataSetSchema_Private_Void_SerializationInfo_StreamingContext_SerializationFormat_SchemaSerializationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001F1EC File Offset: 0x0001D3EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 685659, RefRangeEnd = 685661, XrefRangeStart = 685639, XrefRangeEnd = 685659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeDataSetData(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref remotingFormat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_DeserializeDataSetData_Private_Void_SerializationInfo_StreamingContext_SerializationFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0001F278 File Offset: 0x0001D478
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685661, XrefRangeEnd = 685684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SerializeDataSetProperties(SerializationInfo info, StreamingContext context)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_SerializeDataSetProperties_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001F2F0 File Offset: 0x0001D4F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685684, XrefRangeEnd = 685734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeDataSetProperties(SerializationInfo info, StreamingContext context)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_DeserializeDataSetProperties_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001F368 File Offset: 0x0001D568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685734, XrefRangeEnd = 685774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SerializeRelations(SerializationInfo info, StreamingContext context)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_SerializeRelations_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001F3E0 File Offset: 0x0001D5E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685774, XrefRangeEnd = 685839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeRelations(SerializationInfo info, StreamingContext context)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_DeserializeRelations_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001F458 File Offset: 0x0001D658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685839, XrefRangeEnd = 685843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FailedEnableConstraints()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_FailedEnableConstraints_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x0001F49C File Offset: 0x0001D69C
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x0001F4EC File Offset: 0x0001D6EC
		public unsafe bool CaseSensitive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_get_CaseSensitive_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 685865, RefRangeEnd = 685869, XrefRangeStart = 685843, XrefRangeEnd = 685865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_set_CaseSensitive_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0001F540 File Offset: 0x0001D740
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x0001F590 File Offset: 0x0001D790
		public unsafe bool EnforceConstraints
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_get_EnforceConstraints_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 685888, RefRangeEnd = 685906, XrefRangeStart = 685869, XrefRangeEnd = 685888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_set_EnforceConstraints_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001F5E4 File Offset: 0x0001D7E4
		[CallerCount(0)]
		public unsafe void RestoreEnforceConstraints(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_RestoreEnforceConstraints_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001F638 File Offset: 0x0001D838
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685969, RefRangeEnd = 685970, XrefRangeStart = 685906, XrefRangeEnd = 685969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableConstraints()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_EnableConstraints_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0001F67C File Offset: 0x0001D87C
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x0001F6C8 File Offset: 0x0001D8C8
		public unsafe string DataSetName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_get_DataSetName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 685985, RefRangeEnd = 685992, XrefRangeStart = 685970, XrefRangeEnd = 685985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_set_DataSetName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0001F724 File Offset: 0x0001D924
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x0001F770 File Offset: 0x0001D970
		public unsafe string Namespace
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_get_Namespace_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 686032, RefRangeEnd = 686040, XrefRangeStart = 685992, XrefRangeEnd = 686032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0001F7CC File Offset: 0x0001D9CC
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x0001F818 File Offset: 0x0001DA18
		public unsafe string Prefix
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_get_Prefix_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 686056, RefRangeEnd = 686058, XrefRangeStart = 686040, XrefRangeEnd = 686056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_set_Prefix_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x0001F874 File Offset: 0x0001DA74
		public unsafe PropertyCollection ExtendedProperties
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 686063, RefRangeEnd = 686066, XrefRangeStart = 686058, XrefRangeEnd = 686063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_get_ExtendedProperties_Public_get_PropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0001F8CC File Offset: 0x0001DACC
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0001F924 File Offset: 0x0001DB24
		public unsafe CultureInfo Locale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_get_Locale_Public_get_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 686085, RefRangeEnd = 686087, XrefRangeStart = 686066, XrefRangeEnd = 686085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_set_Locale_Public_set_Void_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0001F980 File Offset: 0x0001DB80
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 686132, RefRangeEnd = 686138, XrefRangeStart = 686087, XrefRangeEnd = 686132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLocaleValue(CultureInfo value, bool userSet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref userSet;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_SetLocaleValue_Internal_Void_CultureInfo_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0001F9EC File Offset: 0x0001DBEC
		[CallerCount(0)]
		public unsafe bool ShouldSerializeLocale()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ShouldSerializeLocale_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0001FA3C File Offset: 0x0001DC3C
		public unsafe override ISite Site
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataSet.NativeMethodInfoPtr_get_Site_Public_Virtual_get_ISite_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISite>(intPtr3) : null;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0001FAA0 File Offset: 0x0001DCA0
		public unsafe DataRelationCollection Relations
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_get_Relations_Public_get_DataRelationCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRelationCollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0001FAF8 File Offset: 0x0001DCF8
		public unsafe DataTableCollection Tables
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_get_Tables_Public_get_DataTableCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTableCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001FB50 File Offset: 0x0001DD50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 686161, RefRangeEnd = 686162, XrefRangeStart = 686138, XrefRangeEnd = 686161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001FB94 File Offset: 0x0001DD94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 686162, XrefRangeEnd = 686301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DataSet Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataSet.NativeMethodInfoPtr_Clone_Public_Virtual_New_DataSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr3) : null;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001FBF8 File Offset: 0x0001DDF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 686301, XrefRangeEnd = 686306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int EstimatedXmlStringSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_EstimatedXmlStringSize_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001FC48 File Offset: 0x0001DE48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 686306, XrefRangeEnd = 686325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetRemotingDiffGram(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_GetRemotingDiffGram_Internal_String_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001FCAC File Offset: 0x0001DEAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 686351, RefRangeEnd = 686352, XrefRangeStart = 686325, XrefRangeEnd = 686351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetXmlSchemaForRemoting(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_GetXmlSchemaForRemoting_Internal_String_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001FD10 File Offset: 0x0001DF10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 686353, RefRangeEnd = 686354, XrefRangeStart = 686352, XrefRangeEnd = 686353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadXmlSchema(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ReadXmlSchema_Public_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0001FD6C File Offset: 0x0001DF6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 686447, RefRangeEnd = 686450, XrefRangeStart = 686354, XrefRangeEnd = 686447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadXmlSchema(XmlReader reader, bool denyResolving)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denyResolving;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ReadXmlSchema_Internal_Void_XmlReader_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0001FDD8 File Offset: 0x0001DFD8
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 686451, RefRangeEnd = 686460, XrefRangeStart = 686450, XrefRangeEnd = 686451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToElement(XmlReader reader, int depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_MoveToElement_Internal_Boolean_XmlReader_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001FE54 File Offset: 0x0001E054
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 686461, RefRangeEnd = 686462, XrefRangeStart = 686460, XrefRangeEnd = 686461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MoveToElement(XmlReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_MoveToElement_Private_Static_Void_XmlReader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0001FEA0 File Offset: 0x0001E0A0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 686463, RefRangeEnd = 686473, XrefRangeStart = 686462, XrefRangeEnd = 686463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadEndElement(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ReadEndElement_Internal_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0001FEFC File Offset: 0x0001E0FC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 686508, RefRangeEnd = 686515, XrefRangeStart = 686473, XrefRangeEnd = 686508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadXSDSchema(XmlReader reader, bool denyResolving)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denyResolving;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ReadXSDSchema_Internal_Void_XmlReader_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0001FF68 File Offset: 0x0001E168
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 686531, RefRangeEnd = 686537, XrefRangeStart = 686515, XrefRangeEnd = 686531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadXDRSchema(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ReadXDRSchema_Internal_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0001FFC4 File Offset: 0x0001E1C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 686564, RefRangeEnd = 686565, XrefRangeStart = 686537, XrefRangeEnd = 686564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteXmlSchema(XmlWriter writer, SchemaFormat schemaFormat, Converter<Type, string> multipleTargetConverter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref schemaFormat;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(multipleTargetConverter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_WriteXmlSchema_Private_Void_XmlWriter_SchemaFormat_Converter_2_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00020048 File Offset: 0x0001E248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 686565, XrefRangeEnd = 686566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlReadMode ReadXml(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ReadXml_Public_XmlReadMode_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x000200B0 File Offset: 0x0001E2B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 686709, RefRangeEnd = 686711, XrefRangeStart = 686566, XrefRangeEnd = 686709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlReadMode ReadXml(XmlReader reader, bool denyResolving)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denyResolving;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ReadXml_Internal_XmlReadMode_XmlReader_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0002012C File Offset: 0x0001E32C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 686748, RefRangeEnd = 686751, XrefRangeStart = 686711, XrefRangeEnd = 686748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InferSchema(XmlDocument xdoc, Il2CppStringArray excludedNamespaces, XmlReadMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xdoc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(excludedNamespaces);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_InferSchema_Internal_Void_XmlDocument_Il2CppStringArray_XmlReadMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x000201B0 File Offset: 0x0001E3B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 686763, RefRangeEnd = 686764, XrefRangeStart = 686751, XrefRangeEnd = 686763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_IsEmpty_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00020200 File Offset: 0x0001E400
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 686915, RefRangeEnd = 686920, XrefRangeStart = 686764, XrefRangeEnd = 686915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadXmlDiffgram(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ReadXmlDiffgram_Private_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0002025C File Offset: 0x0001E45C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 686921, RefRangeEnd = 686922, XrefRangeStart = 686920, XrefRangeEnd = 686921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ReadXml_Public_XmlReadMode_XmlReader_XmlReadMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000202D8 File Offset: 0x0001E4D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 687065, RefRangeEnd = 687068, XrefRangeStart = 686922, XrefRangeEnd = 687065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode, bool denyResolving)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denyResolving;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ReadXml_Internal_XmlReadMode_XmlReader_XmlReadMode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00020368 File Offset: 0x0001E568
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 687101, RefRangeEnd = 687103, XrefRangeStart = 687068, XrefRangeEnd = 687101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteXml(XmlWriter writer, XmlWriteMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_WriteXml_Public_Void_XmlWriter_XmlWriteMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000203D4 File Offset: 0x0001E5D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 687123, RefRangeEnd = 687124, XrefRangeStart = 687103, XrefRangeEnd = 687123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Merge(DataSet dataSet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_Merge_Public_Void_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00020430 File Offset: 0x0001E630
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 687148, RefRangeEnd = 687149, XrefRangeStart = 687124, XrefRangeEnd = 687148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Merge(DataSet dataSet, bool preserveChanges, MissingSchemaAction missingSchemaAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preserveChanges;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref missingSchemaAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_Merge_Public_Void_DataSet_Boolean_MissingSchemaAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x000204B0 File Offset: 0x0001E6B0
		[CallerCount(0)]
		public unsafe virtual void OnPropertyChanging(PropertyChangedEventArgs pcevent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pcevent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataSet.NativeMethodInfoPtr_OnPropertyChanging_Protected_Virtual_New_Void_PropertyChangedEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00020514 File Offset: 0x0001E714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 687149, XrefRangeEnd = 687154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnMergeFailed(MergeFailedEventArgs mfevent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mfevent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_OnMergeFailed_Internal_Void_MergeFailedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00020570 File Offset: 0x0001E770
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 687167, RefRangeEnd = 687176, XrefRangeStart = 687154, XrefRangeEnd = 687167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaiseMergeFailed(DataTable table, string conflict, MissingSchemaAction missingSchemaAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(conflict);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref missingSchemaAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_RaiseMergeFailed_Internal_Void_DataTable_String_MissingSchemaAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x000205F4 File Offset: 0x0001E7F4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 687176, RefRangeEnd = 687181, XrefRangeStart = 687176, XrefRangeEnd = 687176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDataRowCreated(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_OnDataRowCreated_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00020650 File Offset: 0x0001E850
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 687181, RefRangeEnd = 687182, XrefRangeStart = 687181, XrefRangeEnd = 687181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnClearFunctionCalled(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_OnClearFunctionCalled_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x000206AC File Offset: 0x0001E8AC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnRemoveTable(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataSet.NativeMethodInfoPtr_OnRemoveTable_FamOrAssem_Virtual_New_Void_DataTable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00020710 File Offset: 0x0001E910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 687182, XrefRangeEnd = 687183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnRemovedTable(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_OnRemovedTable_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0002076C File Offset: 0x0001E96C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnRemoveRelation(DataRelation relation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataSet.NativeMethodInfoPtr_OnRemoveRelation_Protected_Virtual_New_Void_DataRelation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x000207D0 File Offset: 0x0001E9D0
		[CallerCount(0)]
		public unsafe void OnRemoveRelationHack(DataRelation relation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_OnRemoveRelationHack_Internal_Void_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0002082C File Offset: 0x0001EA2C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 687188, RefRangeEnd = 687192, XrefRangeStart = 687183, XrefRangeEnd = 687188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaisePropertyChanging(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_RaisePropertyChanging_FamOrAssem_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00020888 File Offset: 0x0001EA88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 687193, RefRangeEnd = 687195, XrefRangeStart = 687192, XrefRangeEnd = 687193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataTable> TopLevelTables()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_TopLevelTables_Internal_Il2CppReferenceArray_1_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataTable>>(intPtr3) : null;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x000208E0 File Offset: 0x0001EAE0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 687221, RefRangeEnd = 687224, XrefRangeStart = 687195, XrefRangeEnd = 687221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataTable> TopLevelTables(bool forSchema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref forSchema;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_TopLevelTables_Internal_Il2CppReferenceArray_1_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataTable>>(intPtr3) : null;
			}
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00020948 File Offset: 0x0001EB48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 687224, XrefRangeEnd = 687253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataSet.NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00020998 File Offset: 0x0001EB98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 687290, RefRangeEnd = 687292, XrefRangeStart = 687253, XrefRangeEnd = 687290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateCaseConstraint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ValidateCaseConstraint_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x000209E8 File Offset: 0x0001EBE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 687329, RefRangeEnd = 687331, XrefRangeStart = 687292, XrefRangeEnd = 687329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateLocaleConstraint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_ValidateLocaleConstraint_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00020A38 File Offset: 0x0001EC38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 687331, XrefRangeEnd = 687366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ReadXmlSerializable(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataSet.NativeMethodInfoPtr_ReadXmlSerializable_Protected_Virtual_New_Void_XmlReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00020A9C File Offset: 0x0001EC9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 687366, XrefRangeEnd = 687405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlSchemaComplexType GetDataSetSchema(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_GetDataSetSchema_Public_Static_XmlSchemaComplexType_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexType>(intPtr3) : null;
			}
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00020AFC File Offset: 0x0001ECFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 687405, XrefRangeEnd = 687434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00020B54 File Offset: 0x0001ED54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 687434, XrefRangeEnd = 687450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00020BB0 File Offset: 0x0001EDB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 687450, XrefRangeEnd = 687452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00020C0C File Offset: 0x0001EE0C
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x00020C58 File Offset: 0x0001EE58
		public unsafe string MainTableName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_get_MainTableName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_set_MainTableName_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00020CB4 File Offset: 0x0001EEB4
		public unsafe int ObjectID
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSet.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00020D04 File Offset: 0x0001EF04
		// Note: this type is marked as 'beforefieldinit'.
		static DataSet()
		{
			Il2CppClassPointerStore<DataSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataSet>.NativeClassPtr);
			DataSet.NativeFieldInfoPtr__defaultViewManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_defaultViewManager");
			DataSet.NativeFieldInfoPtr__tableCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_tableCollection");
			DataSet.NativeFieldInfoPtr__relationCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_relationCollection");
			DataSet.NativeFieldInfoPtr__extendedProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_extendedProperties");
			DataSet.NativeFieldInfoPtr__dataSetName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_dataSetName");
			DataSet.NativeFieldInfoPtr__datasetPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_datasetPrefix");
			DataSet.NativeFieldInfoPtr__namespaceURI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_namespaceURI");
			DataSet.NativeFieldInfoPtr__enforceConstraints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_enforceConstraints");
			DataSet.NativeFieldInfoPtr__caseSensitive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_caseSensitive");
			DataSet.NativeFieldInfoPtr__culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_culture");
			DataSet.NativeFieldInfoPtr__cultureUserSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_cultureUserSet");
			DataSet.NativeFieldInfoPtr__fInReadXml = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_fInReadXml");
			DataSet.NativeFieldInfoPtr__fInLoadDiffgram = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_fInLoadDiffgram");
			DataSet.NativeFieldInfoPtr__fTopLevelTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_fTopLevelTable");
			DataSet.NativeFieldInfoPtr__fInitInProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_fInitInProgress");
			DataSet.NativeFieldInfoPtr__fEnableCascading = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_fEnableCascading");
			DataSet.NativeFieldInfoPtr__fIsSchemaLoading = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_fIsSchemaLoading");
			DataSet.NativeFieldInfoPtr__mainTableName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_mainTableName");
			DataSet.NativeFieldInfoPtr__remotingFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_remotingFormat");
			DataSet.NativeFieldInfoPtr__defaultViewManagerLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_defaultViewManagerLock");
			DataSet.NativeFieldInfoPtr_s_objectTypeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "s_objectTypeCount");
			DataSet.NativeFieldInfoPtr__objectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_objectID");
			DataSet.NativeFieldInfoPtr_s_schemaTypeForWSDL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "s_schemaTypeForWSDL");
			DataSet.NativeFieldInfoPtr__useDataSetSchemaOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_useDataSetSchemaOnly");
			DataSet.NativeFieldInfoPtr__udtIsWrapped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "_udtIsWrapped");
			DataSet.NativeFieldInfoPtr_PropertyChanging = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "PropertyChanging");
			DataSet.NativeFieldInfoPtr_MergeFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "MergeFailed");
			DataSet.NativeFieldInfoPtr_DataRowCreated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "DataRowCreated");
			DataSet.NativeFieldInfoPtr_ClearFunctionCalled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataSet>.NativeClassPtr, "ClearFunctionCalled");
			DataSet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664132);
			DataSet.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664133);
			DataSet.NativeMethodInfoPtr_get_RemotingFormat_Public_get_SerializationFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664134);
			DataSet.NativeMethodInfoPtr_set_RemotingFormat_Public_set_Void_SerializationFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664135);
			DataSet.NativeMethodInfoPtr_get_SchemaSerializationMode_Public_Virtual_New_get_SchemaSerializationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664136);
			DataSet.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664137);
			DataSet.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664138);
			DataSet.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664139);
			DataSet.NativeMethodInfoPtr_InitializeDerivedDataSet_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664140);
			DataSet.NativeMethodInfoPtr_SerializeDataSet_Private_Void_SerializationInfo_StreamingContext_SerializationFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664141);
			DataSet.NativeMethodInfoPtr_DeserializeDataSet_Internal_Void_SerializationInfo_StreamingContext_SerializationFormat_SchemaSerializationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664142);
			DataSet.NativeMethodInfoPtr_DeserializeDataSetSchema_Private_Void_SerializationInfo_StreamingContext_SerializationFormat_SchemaSerializationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664143);
			DataSet.NativeMethodInfoPtr_DeserializeDataSetData_Private_Void_SerializationInfo_StreamingContext_SerializationFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664144);
			DataSet.NativeMethodInfoPtr_SerializeDataSetProperties_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664145);
			DataSet.NativeMethodInfoPtr_DeserializeDataSetProperties_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664146);
			DataSet.NativeMethodInfoPtr_SerializeRelations_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664147);
			DataSet.NativeMethodInfoPtr_DeserializeRelations_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664148);
			DataSet.NativeMethodInfoPtr_FailedEnableConstraints_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664149);
			DataSet.NativeMethodInfoPtr_get_CaseSensitive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664150);
			DataSet.NativeMethodInfoPtr_set_CaseSensitive_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664151);
			DataSet.NativeMethodInfoPtr_get_EnforceConstraints_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664152);
			DataSet.NativeMethodInfoPtr_set_EnforceConstraints_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664153);
			DataSet.NativeMethodInfoPtr_RestoreEnforceConstraints_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664154);
			DataSet.NativeMethodInfoPtr_EnableConstraints_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664155);
			DataSet.NativeMethodInfoPtr_get_DataSetName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664156);
			DataSet.NativeMethodInfoPtr_set_DataSetName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664157);
			DataSet.NativeMethodInfoPtr_get_Namespace_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664158);
			DataSet.NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664159);
			DataSet.NativeMethodInfoPtr_get_Prefix_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664160);
			DataSet.NativeMethodInfoPtr_set_Prefix_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664161);
			DataSet.NativeMethodInfoPtr_get_ExtendedProperties_Public_get_PropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664162);
			DataSet.NativeMethodInfoPtr_get_Locale_Public_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664163);
			DataSet.NativeMethodInfoPtr_set_Locale_Public_set_Void_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664164);
			DataSet.NativeMethodInfoPtr_SetLocaleValue_Internal_Void_CultureInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664165);
			DataSet.NativeMethodInfoPtr_ShouldSerializeLocale_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664166);
			DataSet.NativeMethodInfoPtr_get_Site_Public_Virtual_get_ISite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664167);
			DataSet.NativeMethodInfoPtr_get_Relations_Public_get_DataRelationCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664168);
			DataSet.NativeMethodInfoPtr_get_Tables_Public_get_DataTableCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664169);
			DataSet.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664170);
			DataSet.NativeMethodInfoPtr_Clone_Public_Virtual_New_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664171);
			DataSet.NativeMethodInfoPtr_EstimatedXmlStringSize_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664172);
			DataSet.NativeMethodInfoPtr_GetRemotingDiffGram_Internal_String_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664173);
			DataSet.NativeMethodInfoPtr_GetXmlSchemaForRemoting_Internal_String_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664174);
			DataSet.NativeMethodInfoPtr_ReadXmlSchema_Public_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664175);
			DataSet.NativeMethodInfoPtr_ReadXmlSchema_Internal_Void_XmlReader_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664176);
			DataSet.NativeMethodInfoPtr_MoveToElement_Internal_Boolean_XmlReader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664177);
			DataSet.NativeMethodInfoPtr_MoveToElement_Private_Static_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664178);
			DataSet.NativeMethodInfoPtr_ReadEndElement_Internal_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664179);
			DataSet.NativeMethodInfoPtr_ReadXSDSchema_Internal_Void_XmlReader_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664180);
			DataSet.NativeMethodInfoPtr_ReadXDRSchema_Internal_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664181);
			DataSet.NativeMethodInfoPtr_WriteXmlSchema_Private_Void_XmlWriter_SchemaFormat_Converter_2_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664182);
			DataSet.NativeMethodInfoPtr_ReadXml_Public_XmlReadMode_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664183);
			DataSet.NativeMethodInfoPtr_ReadXml_Internal_XmlReadMode_XmlReader_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664184);
			DataSet.NativeMethodInfoPtr_InferSchema_Internal_Void_XmlDocument_Il2CppStringArray_XmlReadMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664185);
			DataSet.NativeMethodInfoPtr_IsEmpty_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664186);
			DataSet.NativeMethodInfoPtr_ReadXmlDiffgram_Private_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664187);
			DataSet.NativeMethodInfoPtr_ReadXml_Public_XmlReadMode_XmlReader_XmlReadMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664188);
			DataSet.NativeMethodInfoPtr_ReadXml_Internal_XmlReadMode_XmlReader_XmlReadMode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664189);
			DataSet.NativeMethodInfoPtr_WriteXml_Public_Void_XmlWriter_XmlWriteMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664190);
			DataSet.NativeMethodInfoPtr_Merge_Public_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664191);
			DataSet.NativeMethodInfoPtr_Merge_Public_Void_DataSet_Boolean_MissingSchemaAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664192);
			DataSet.NativeMethodInfoPtr_OnPropertyChanging_Protected_Virtual_New_Void_PropertyChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664193);
			DataSet.NativeMethodInfoPtr_OnMergeFailed_Internal_Void_MergeFailedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664194);
			DataSet.NativeMethodInfoPtr_RaiseMergeFailed_Internal_Void_DataTable_String_MissingSchemaAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664195);
			DataSet.NativeMethodInfoPtr_OnDataRowCreated_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664196);
			DataSet.NativeMethodInfoPtr_OnClearFunctionCalled_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664197);
			DataSet.NativeMethodInfoPtr_OnRemoveTable_FamOrAssem_Virtual_New_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664198);
			DataSet.NativeMethodInfoPtr_OnRemovedTable_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664199);
			DataSet.NativeMethodInfoPtr_OnRemoveRelation_Protected_Virtual_New_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664200);
			DataSet.NativeMethodInfoPtr_OnRemoveRelationHack_Internal_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664201);
			DataSet.NativeMethodInfoPtr_RaisePropertyChanging_FamOrAssem_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664202);
			DataSet.NativeMethodInfoPtr_TopLevelTables_Internal_Il2CppReferenceArray_1_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664203);
			DataSet.NativeMethodInfoPtr_TopLevelTables_Internal_Il2CppReferenceArray_1_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664204);
			DataSet.NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664205);
			DataSet.NativeMethodInfoPtr_ValidateCaseConstraint_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664206);
			DataSet.NativeMethodInfoPtr_ValidateLocaleConstraint_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664207);
			DataSet.NativeMethodInfoPtr_ReadXmlSerializable_Protected_Virtual_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664208);
			DataSet.NativeMethodInfoPtr_GetDataSetSchema_Public_Static_XmlSchemaComplexType_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664209);
			DataSet.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664210);
			DataSet.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664211);
			DataSet.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664212);
			DataSet.NativeMethodInfoPtr_get_MainTableName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664213);
			DataSet.NativeMethodInfoPtr_set_MainTableName_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664214);
			DataSet.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSet>.NativeClassPtr, 100664215);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00009EE4 File Offset: 0x000080E4
		public DataSet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x00021608 File Offset: 0x0001F808
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x0002163C File Offset: 0x0001F83C
		public unsafe DataViewManager _defaultViewManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__defaultViewManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataViewManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__defaultViewManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00021664 File Offset: 0x0001F864
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x00021698 File Offset: 0x0001F898
		public unsafe DataTableCollection _tableCollection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__tableCollection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTableCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__tableCollection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x000216C0 File Offset: 0x0001F8C0
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x000216F4 File Offset: 0x0001F8F4
		public unsafe DataRelationCollection _relationCollection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__relationCollection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRelationCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__relationCollection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0002171C File Offset: 0x0001F91C
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x00021750 File Offset: 0x0001F950
		public unsafe PropertyCollection _extendedProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__extendedProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__extendedProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x00021778 File Offset: 0x0001F978
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x000217A1 File Offset: 0x0001F9A1
		public unsafe string _dataSetName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__dataSetName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__dataSetName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x000217C8 File Offset: 0x0001F9C8
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x000217F1 File Offset: 0x0001F9F1
		public unsafe string _datasetPrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__datasetPrefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__datasetPrefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x00021818 File Offset: 0x0001FA18
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x00021841 File Offset: 0x0001FA41
		public unsafe string _namespaceURI
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__namespaceURI);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__namespaceURI), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x00021868 File Offset: 0x0001FA68
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x00021890 File Offset: 0x0001FA90
		public unsafe bool _enforceConstraints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__enforceConstraints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__enforceConstraints)) = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x000218B4 File Offset: 0x0001FAB4
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x000218DC File Offset: 0x0001FADC
		public unsafe bool _caseSensitive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__caseSensitive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__caseSensitive)) = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x00021900 File Offset: 0x0001FB00
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x00021934 File Offset: 0x0001FB34
		public unsafe CultureInfo _culture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__culture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__culture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0002195C File Offset: 0x0001FB5C
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x00021984 File Offset: 0x0001FB84
		public unsafe bool _cultureUserSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__cultureUserSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__cultureUserSet)) = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x000219A8 File Offset: 0x0001FBA8
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x000219D0 File Offset: 0x0001FBD0
		public unsafe bool _fInReadXml
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__fInReadXml);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__fInReadXml)) = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x000219F4 File Offset: 0x0001FBF4
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x00021A1C File Offset: 0x0001FC1C
		public unsafe bool _fInLoadDiffgram
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__fInLoadDiffgram);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__fInLoadDiffgram)) = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x00021A40 File Offset: 0x0001FC40
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x00021A68 File Offset: 0x0001FC68
		public unsafe bool _fTopLevelTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__fTopLevelTable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__fTopLevelTable)) = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x00021A8C File Offset: 0x0001FC8C
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x00021AB4 File Offset: 0x0001FCB4
		public unsafe bool _fInitInProgress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__fInitInProgress);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__fInitInProgress)) = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00021AD8 File Offset: 0x0001FCD8
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x00021B00 File Offset: 0x0001FD00
		public unsafe bool _fEnableCascading
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__fEnableCascading);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__fEnableCascading)) = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x00021B24 File Offset: 0x0001FD24
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x00021B4C File Offset: 0x0001FD4C
		public unsafe bool _fIsSchemaLoading
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__fIsSchemaLoading);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__fIsSchemaLoading)) = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x00021B70 File Offset: 0x0001FD70
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x00021B99 File Offset: 0x0001FD99
		public unsafe string _mainTableName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__mainTableName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__mainTableName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x00021BC0 File Offset: 0x0001FDC0
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x00021BE8 File Offset: 0x0001FDE8
		public unsafe SerializationFormat _remotingFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__remotingFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__remotingFormat)) = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x00021C0C File Offset: 0x0001FE0C
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x00021C40 File Offset: 0x0001FE40
		public unsafe Object _defaultViewManagerLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__defaultViewManagerLock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__defaultViewManagerLock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x00021C68 File Offset: 0x0001FE68
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x00021C86 File Offset: 0x0001FE86
		public unsafe static int s_objectTypeCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DataSet.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataSet.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&value));
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x00021C98 File Offset: 0x0001FE98
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x00021CC0 File Offset: 0x0001FEC0
		public unsafe int _objectID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__objectID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__objectID)) = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x00021CE4 File Offset: 0x0001FEE4
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x00021D0F File Offset: 0x0001FF0F
		public unsafe static XmlSchemaComplexType s_schemaTypeForWSDL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DataSet.NativeFieldInfoPtr_s_schemaTypeForWSDL, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataSet.NativeFieldInfoPtr_s_schemaTypeForWSDL, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00021D24 File Offset: 0x0001FF24
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x00021D4C File Offset: 0x0001FF4C
		public unsafe bool _useDataSetSchemaOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__useDataSetSchemaOnly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__useDataSetSchemaOnly)) = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00021D70 File Offset: 0x0001FF70
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x00021D98 File Offset: 0x0001FF98
		public unsafe bool _udtIsWrapped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__udtIsWrapped);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr__udtIsWrapped)) = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x00021DBC File Offset: 0x0001FFBC
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x00021DF0 File Offset: 0x0001FFF0
		public unsafe PropertyChangedEventHandler PropertyChanging
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr_PropertyChanging);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyChangedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr_PropertyChanging), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x00021E18 File Offset: 0x00020018
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x00021E4C File Offset: 0x0002004C
		public unsafe MergeFailedEventHandler MergeFailed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr_MergeFailed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MergeFailedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr_MergeFailed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x00021E74 File Offset: 0x00020074
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x00021EA8 File Offset: 0x000200A8
		public unsafe DataRowCreatedEventHandler DataRowCreated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr_DataRowCreated);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRowCreatedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr_DataRowCreated), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x00021ED0 File Offset: 0x000200D0
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x00021F04 File Offset: 0x00020104
		public unsafe DataSetClearEventhandler ClearFunctionCalled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr_ClearFunctionCalled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSetClearEventhandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataSet.NativeFieldInfoPtr_ClearFunctionCalled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeFieldInfoPtr__defaultViewManager;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeFieldInfoPtr__tableCollection;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeFieldInfoPtr__relationCollection;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeFieldInfoPtr__extendedProperties;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeFieldInfoPtr__dataSetName;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeFieldInfoPtr__datasetPrefix;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeFieldInfoPtr__namespaceURI;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeFieldInfoPtr__enforceConstraints;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeFieldInfoPtr__caseSensitive;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeFieldInfoPtr__culture;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeFieldInfoPtr__cultureUserSet;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeFieldInfoPtr__fInReadXml;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeFieldInfoPtr__fInLoadDiffgram;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeFieldInfoPtr__fTopLevelTable;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeFieldInfoPtr__fInitInProgress;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeFieldInfoPtr__fEnableCascading;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeFieldInfoPtr__fIsSchemaLoading;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeFieldInfoPtr__mainTableName;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeFieldInfoPtr__remotingFormat;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeFieldInfoPtr__defaultViewManagerLock;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeFieldInfoPtr_s_objectTypeCount;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeFieldInfoPtr__objectID;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeFieldInfoPtr_s_schemaTypeForWSDL;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeFieldInfoPtr__useDataSetSchemaOnly;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeFieldInfoPtr__udtIsWrapped;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeFieldInfoPtr_PropertyChanging;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeFieldInfoPtr_MergeFailed;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeFieldInfoPtr_DataRowCreated;

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeFieldInfoPtr_ClearFunctionCalled;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_get_RemotingFormat_Public_get_SerializationFormat_0;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeMethodInfoPtr_set_RemotingFormat_Public_set_Void_SerializationFormat_0;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaSerializationMode_Public_Virtual_New_get_SchemaSerializationMode_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_Boolean_0;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeMethodInfoPtr_InitializeDerivedDataSet_Protected_Virtual_New_Void_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr_SerializeDataSet_Private_Void_SerializationInfo_StreamingContext_SerializationFormat_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeDataSet_Internal_Void_SerializationInfo_StreamingContext_SerializationFormat_SchemaSerializationMode_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeDataSetSchema_Private_Void_SerializationInfo_StreamingContext_SerializationFormat_SchemaSerializationMode_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeDataSetData_Private_Void_SerializationInfo_StreamingContext_SerializationFormat_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_SerializeDataSetProperties_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeDataSetProperties_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr_SerializeRelations_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeRelations_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_FailedEnableConstraints_Internal_Void_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr_get_CaseSensitive_Public_get_Boolean_0;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeMethodInfoPtr_set_CaseSensitive_Public_set_Void_Boolean_0;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeMethodInfoPtr_get_EnforceConstraints_Public_get_Boolean_0;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeMethodInfoPtr_set_EnforceConstraints_Public_set_Void_Boolean_0;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeMethodInfoPtr_RestoreEnforceConstraints_Internal_Void_Boolean_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeMethodInfoPtr_EnableConstraints_Internal_Void_0;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr_get_DataSetName_Public_get_String_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr_set_DataSetName_Public_set_Void_String_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_get_Namespace_Public_get_String_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_get_String_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr_set_Prefix_Public_set_Void_String_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_get_ExtendedProperties_Public_get_PropertyCollection_0;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeMethodInfoPtr_get_Locale_Public_get_CultureInfo_0;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeMethodInfoPtr_set_Locale_Public_set_Void_CultureInfo_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr_SetLocaleValue_Internal_Void_CultureInfo_Boolean_0;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSerializeLocale_Internal_Boolean_0;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeMethodInfoPtr_get_Site_Public_Virtual_get_ISite_0;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeMethodInfoPtr_get_Relations_Public_get_DataRelationCollection_0;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeMethodInfoPtr_get_Tables_Public_get_DataTableCollection_0;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_New_DataSet_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_EstimatedXmlStringSize_Internal_Int32_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_GetRemotingDiffGram_Internal_String_DataTable_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlSchemaForRemoting_Internal_String_DataTable_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_ReadXmlSchema_Public_Void_XmlReader_0;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr_ReadXmlSchema_Internal_Void_XmlReader_Boolean_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr_MoveToElement_Internal_Boolean_XmlReader_Int32_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_MoveToElement_Private_Static_Void_XmlReader_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr_ReadEndElement_Internal_Void_XmlReader_0;

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeMethodInfoPtr_ReadXSDSchema_Internal_Void_XmlReader_Boolean_0;

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeMethodInfoPtr_ReadXDRSchema_Internal_Void_XmlReader_0;

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeMethodInfoPtr_WriteXmlSchema_Private_Void_XmlWriter_SchemaFormat_Converter_2_Type_String_0;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeMethodInfoPtr_ReadXml_Public_XmlReadMode_XmlReader_0;

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeMethodInfoPtr_ReadXml_Internal_XmlReadMode_XmlReader_Boolean_0;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeMethodInfoPtr_InferSchema_Internal_Void_XmlDocument_Il2CppStringArray_XmlReadMode_0;

		// Token: 0x04000454 RID: 1108
		private static readonly IntPtr NativeMethodInfoPtr_IsEmpty_Private_Boolean_0;

		// Token: 0x04000455 RID: 1109
		private static readonly IntPtr NativeMethodInfoPtr_ReadXmlDiffgram_Private_Void_XmlReader_0;

		// Token: 0x04000456 RID: 1110
		private static readonly IntPtr NativeMethodInfoPtr_ReadXml_Public_XmlReadMode_XmlReader_XmlReadMode_0;

		// Token: 0x04000457 RID: 1111
		private static readonly IntPtr NativeMethodInfoPtr_ReadXml_Internal_XmlReadMode_XmlReader_XmlReadMode_Boolean_0;

		// Token: 0x04000458 RID: 1112
		private static readonly IntPtr NativeMethodInfoPtr_WriteXml_Public_Void_XmlWriter_XmlWriteMode_0;

		// Token: 0x04000459 RID: 1113
		private static readonly IntPtr NativeMethodInfoPtr_Merge_Public_Void_DataSet_0;

		// Token: 0x0400045A RID: 1114
		private static readonly IntPtr NativeMethodInfoPtr_Merge_Public_Void_DataSet_Boolean_MissingSchemaAction_0;

		// Token: 0x0400045B RID: 1115
		private static readonly IntPtr NativeMethodInfoPtr_OnPropertyChanging_Protected_Virtual_New_Void_PropertyChangedEventArgs_0;

		// Token: 0x0400045C RID: 1116
		private static readonly IntPtr NativeMethodInfoPtr_OnMergeFailed_Internal_Void_MergeFailedEventArgs_0;

		// Token: 0x0400045D RID: 1117
		private static readonly IntPtr NativeMethodInfoPtr_RaiseMergeFailed_Internal_Void_DataTable_String_MissingSchemaAction_0;

		// Token: 0x0400045E RID: 1118
		private static readonly IntPtr NativeMethodInfoPtr_OnDataRowCreated_Internal_Void_DataRow_0;

		// Token: 0x0400045F RID: 1119
		private static readonly IntPtr NativeMethodInfoPtr_OnClearFunctionCalled_Internal_Void_DataTable_0;

		// Token: 0x04000460 RID: 1120
		private static readonly IntPtr NativeMethodInfoPtr_OnRemoveTable_FamOrAssem_Virtual_New_Void_DataTable_0;

		// Token: 0x04000461 RID: 1121
		private static readonly IntPtr NativeMethodInfoPtr_OnRemovedTable_Internal_Void_DataTable_0;

		// Token: 0x04000462 RID: 1122
		private static readonly IntPtr NativeMethodInfoPtr_OnRemoveRelation_Protected_Virtual_New_Void_DataRelation_0;

		// Token: 0x04000463 RID: 1123
		private static readonly IntPtr NativeMethodInfoPtr_OnRemoveRelationHack_Internal_Void_DataRelation_0;

		// Token: 0x04000464 RID: 1124
		private static readonly IntPtr NativeMethodInfoPtr_RaisePropertyChanging_FamOrAssem_Void_String_0;

		// Token: 0x04000465 RID: 1125
		private static readonly IntPtr NativeMethodInfoPtr_TopLevelTables_Internal_Il2CppReferenceArray_1_DataTable_0;

		// Token: 0x04000466 RID: 1126
		private static readonly IntPtr NativeMethodInfoPtr_TopLevelTables_Internal_Il2CppReferenceArray_1_DataTable_Boolean_0;

		// Token: 0x04000467 RID: 1127
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_0;

		// Token: 0x04000468 RID: 1128
		private static readonly IntPtr NativeMethodInfoPtr_ValidateCaseConstraint_Internal_Boolean_0;

		// Token: 0x04000469 RID: 1129
		private static readonly IntPtr NativeMethodInfoPtr_ValidateLocaleConstraint_Internal_Boolean_0;

		// Token: 0x0400046A RID: 1130
		private static readonly IntPtr NativeMethodInfoPtr_ReadXmlSerializable_Protected_Virtual_New_Void_XmlReader_0;

		// Token: 0x0400046B RID: 1131
		private static readonly IntPtr NativeMethodInfoPtr_GetDataSetSchema_Public_Static_XmlSchemaComplexType_XmlSchemaSet_0;

		// Token: 0x0400046C RID: 1132
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x0400046D RID: 1133
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x0400046E RID: 1134
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x0400046F RID: 1135
		private static readonly IntPtr NativeMethodInfoPtr_get_MainTableName_Internal_get_String_0;

		// Token: 0x04000470 RID: 1136
		private static readonly IntPtr NativeMethodInfoPtr_set_MainTableName_Internal_set_Void_String_0;

		// Token: 0x04000471 RID: 1137
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0;
	}
}
