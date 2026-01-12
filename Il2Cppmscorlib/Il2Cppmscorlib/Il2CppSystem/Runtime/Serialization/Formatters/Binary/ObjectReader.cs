using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000507 RID: 1287
	public sealed class ObjectReader : Object
	{
		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x06003F25 RID: 16165 RVA: 0x00158ED0 File Offset: 0x001570D0
		public unsafe SerStack ValueFixupStack
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1331595, RefRangeEnd = 1331596, XrefRangeStart = 1331588, XrefRangeEnd = 1331595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_get_ValueFixupStack_Private_get_SerStack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerStack>(intPtr3) : null;
			}
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x06003F26 RID: 16166 RVA: 0x00158F28 File Offset: 0x00157128
		// (set) Token: 0x06003F27 RID: 16167 RVA: 0x00158F80 File Offset: 0x00157180
		public unsafe Object TopObject
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_get_TopObject_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1331598, RefRangeEnd = 1331601, XrefRangeStart = 1331596, XrefRangeEnd = 1331598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_set_TopObject_Internal_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003F28 RID: 16168 RVA: 0x00158FDC File Offset: 0x001571DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331601, XrefRangeEnd = 1331622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectReader(Stream stream, ISurrogateSelector selector, StreamingContext context, InternalFE formatterEnums, SerializationBinder binder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatterEnums);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr__ctor_Internal_Void_Stream_ISurrogateSelector_StreamingContext_InternalFE_SerializationBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F29 RID: 16169 RVA: 0x001590A4 File Offset: 0x001572A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331651, RefRangeEnd = 1331652, XrefRangeStart = 1331622, XrefRangeEnd = 1331651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Deserialize(HeaderHandler handler, __BinaryParser serParser, bool fCheck)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serParser);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fCheck;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_Deserialize_Internal_Object_HeaderHandler___BinaryParser_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003F2A RID: 16170 RVA: 0x0015913C File Offset: 0x0015733C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1331655, RefRangeEnd = 1331657, XrefRangeStart = 1331652, XrefRangeEnd = 1331655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasSurrogate(Type t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_HasSurrogate_Private_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003F2B RID: 16171 RVA: 0x001591A4 File Offset: 0x001573A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1331658, RefRangeEnd = 1331660, XrefRangeStart = 1331657, XrefRangeEnd = 1331658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckSerializable(Type t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_CheckSerializable_Private_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F2C RID: 16172 RVA: 0x00159200 File Offset: 0x00157400
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1331677, RefRangeEnd = 1331679, XrefRangeStart = 1331660, XrefRangeEnd = 1331677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitFullDeserialization()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_InitFullDeserialization_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F2D RID: 16173 RVA: 0x00159244 File Offset: 0x00157444
		[CallerCount(0)]
		public unsafe Object CrossAppDomainArray(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_CrossAppDomainArray_Internal_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003F2E RID: 16174 RVA: 0x001592AC File Offset: 0x001574AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331680, RefRangeEnd = 1331681, XrefRangeStart = 1331679, XrefRangeEnd = 1331680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReadObjectInfo CreateReadObjectInfo(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_CreateReadObjectInfo_Internal_ReadObjectInfo_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadObjectInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06003F2F RID: 16175 RVA: 0x0015931C File Offset: 0x0015751C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331695, RefRangeEnd = 1331696, XrefRangeStart = 1331681, XrefRangeEnd = 1331695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReadObjectInfo CreateReadObjectInfo(Type objectType, Il2CppStringArray memberNames, Il2CppReferenceArray<Type> memberTypes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNames);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_CreateReadObjectInfo_Internal_ReadObjectInfo_Type_Il2CppStringArray_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadObjectInfo>(intPtr3) : null;
		}

		// Token: 0x06003F30 RID: 16176 RVA: 0x001593BC File Offset: 0x001575BC
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1331700, RefRangeEnd = 1331713, XrefRangeStart = 1331696, XrefRangeEnd = 1331700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Parse(ParseRecord pr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_Parse_Internal_Void_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F31 RID: 16177 RVA: 0x00159418 File Offset: 0x00157618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331713, XrefRangeEnd = 1331770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseError(ParseRecord processing, ParseRecord onStack)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(processing);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onStack);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_ParseError_Private_Void_ParseRecord_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F32 RID: 16178 RVA: 0x0015948C File Offset: 0x0015768C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331770, XrefRangeEnd = 1331772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseSerializedStreamHeader(ParseRecord pr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_ParseSerializedStreamHeader_Private_Void_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x001594E8 File Offset: 0x001576E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331772, XrefRangeEnd = 1331773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseSerializedStreamHeaderEnd(ParseRecord pr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_ParseSerializedStreamHeaderEnd_Private_Void_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x00159544 File Offset: 0x00157744
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1331791, RefRangeEnd = 1331793, XrefRangeStart = 1331773, XrefRangeEnd = 1331791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseObject(ParseRecord pr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_ParseObject_Private_Void_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x001595A0 File Offset: 0x001577A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1331804, RefRangeEnd = 1331807, XrefRangeStart = 1331793, XrefRangeEnd = 1331804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseObjectEnd(ParseRecord pr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_ParseObjectEnd_Private_Void_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F36 RID: 16182 RVA: 0x001595FC File Offset: 0x001577FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331807, XrefRangeEnd = 1331826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseArray(ParseRecord pr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_ParseArray_Private_Void_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F37 RID: 16183 RVA: 0x00159658 File Offset: 0x00157858
		[CallerCount(0)]
		public unsafe void NextRectangleMap(ParseRecord pr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_NextRectangleMap_Private_Void_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F38 RID: 16184 RVA: 0x001596B4 File Offset: 0x001578B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331916, RefRangeEnd = 1331917, XrefRangeStart = 1331826, XrefRangeEnd = 1331916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseArrayMember(ParseRecord pr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_ParseArrayMember_Private_Void_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F39 RID: 16185 RVA: 0x00159710 File Offset: 0x00157910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331917, XrefRangeEnd = 1331918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseArrayMemberEnd(ParseRecord pr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_ParseArrayMemberEnd_Private_Void_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F3A RID: 16186 RVA: 0x0015976C File Offset: 0x0015796C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331945, RefRangeEnd = 1331946, XrefRangeStart = 1331918, XrefRangeEnd = 1331945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseMember(ParseRecord pr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_ParseMember_Private_Void_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F3B RID: 16187 RVA: 0x001597C8 File Offset: 0x001579C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331946, XrefRangeEnd = 1331948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseMemberEnd(ParseRecord pr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_ParseMemberEnd_Private_Void_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003F3C RID: 16188 RVA: 0x00159824 File Offset: 0x00157A24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331952, RefRangeEnd = 1331953, XrefRangeStart = 1331948, XrefRangeEnd = 1331952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseString(ParseRecord pr, ParseRecord parentPr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentPr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_ParseString_Private_Void_ParseRecord_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F3D RID: 16189 RVA: 0x00159898 File Offset: 0x00157A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331953, XrefRangeEnd = 1331956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterObject(Object obj, ParseRecord pr, ParseRecord objectPr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pr);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectPr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_RegisterObject_Private_Void_Object_ParseRecord_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F3E RID: 16190 RVA: 0x00159924 File Offset: 0x00157B24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331956, XrefRangeEnd = 1331959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterObject(Object obj, ParseRecord pr, ParseRecord objectPr, bool bIsString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pr);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectPr);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bIsString;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_RegisterObject_Private_Void_Object_ParseRecord_ParseRecord_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F3F RID: 16191 RVA: 0x001599C0 File Offset: 0x00157BC0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1331961, RefRangeEnd = 1331973, XrefRangeStart = 1331959, XrefRangeEnd = 1331961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long GetId(long objectId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objectId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_GetId_Internal_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003F40 RID: 16192 RVA: 0x00159A24 File Offset: 0x00157C24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331973, XrefRangeEnd = 1331974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type Bind(string assemblyString, string typeString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeString);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_Bind_Internal_Type_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06003F41 RID: 16193 RVA: 0x00159AAC File Offset: 0x00157CAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332014, RefRangeEnd = 1332015, XrefRangeStart = 1331974, XrefRangeEnd = 1332014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type FastBindToType(string assemblyName, string typeName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_FastBindToType_Internal_Type_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06003F42 RID: 16194 RVA: 0x00159B34 File Offset: 0x00157D34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332018, RefRangeEnd = 1332019, XrefRangeStart = 1332015, XrefRangeEnd = 1332018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Assembly ResolveSimpleAssemblyName(AssemblyName assemblyName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assemblyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_ResolveSimpleAssemblyName_Private_Static_Assembly_AssemblyName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
			}
		}

		// Token: 0x06003F43 RID: 16195 RVA: 0x00159B94 File Offset: 0x00157D94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332047, RefRangeEnd = 1332048, XrefRangeStart = 1332019, XrefRangeEnd = 1332047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSimplyNamedTypeFromAssembly(Assembly assm, string typeName, ref Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeName);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_GetSimplyNamedTypeFromAssembly_Private_Static_Void_Assembly_String_byref_Type_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			type = ((intPtr4 == 0) ? null : new Type(intPtr4));
		}

		// Token: 0x06003F44 RID: 16196 RVA: 0x00159C30 File Offset: 0x00157E30
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1332052, RefRangeEnd = 1332055, XrefRangeStart = 1332048, XrefRangeEnd = 1332052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetType(BinaryAssemblyInfo assemblyInfo, string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assemblyInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_GetType_Internal_Type_BinaryAssemblyInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06003F45 RID: 16197 RVA: 0x00159CB8 File Offset: 0x00157EB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332066, RefRangeEnd = 1332067, XrefRangeStart = 1332055, XrefRangeEnd = 1332066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckTypeForwardedTo(Assembly sourceAssembly, Assembly destAssembly, Type resolvedType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceAssembly);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destAssembly);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resolvedType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.NativeMethodInfoPtr_CheckTypeForwardedTo_Private_Static_Void_Assembly_Assembly_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F46 RID: 16198 RVA: 0x00159D34 File Offset: 0x00157F34
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectReader()
		{
			Il2CppClassPointerStore<ObjectReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "ObjectReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr);
			ObjectReader.NativeFieldInfoPtr_m_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "m_stream");
			ObjectReader.NativeFieldInfoPtr_m_surrogates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "m_surrogates");
			ObjectReader.NativeFieldInfoPtr_m_context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "m_context");
			ObjectReader.NativeFieldInfoPtr_m_objectManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "m_objectManager");
			ObjectReader.NativeFieldInfoPtr_formatterEnums = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "formatterEnums");
			ObjectReader.NativeFieldInfoPtr_m_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "m_binder");
			ObjectReader.NativeFieldInfoPtr_topId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "topId");
			ObjectReader.NativeFieldInfoPtr_bSimpleAssembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "bSimpleAssembly");
			ObjectReader.NativeFieldInfoPtr_handlerObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "handlerObject");
			ObjectReader.NativeFieldInfoPtr_m_topObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "m_topObject");
			ObjectReader.NativeFieldInfoPtr_headers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "headers");
			ObjectReader.NativeFieldInfoPtr_handler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "handler");
			ObjectReader.NativeFieldInfoPtr_serObjectInfoInit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "serObjectInfoInit");
			ObjectReader.NativeFieldInfoPtr_m_formatterConverter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "m_formatterConverter");
			ObjectReader.NativeFieldInfoPtr_stack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "stack");
			ObjectReader.NativeFieldInfoPtr_valueFixupStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "valueFixupStack");
			ObjectReader.NativeFieldInfoPtr_crossAppDomainArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "crossAppDomainArray");
			ObjectReader.NativeFieldInfoPtr_bFullDeserialization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "bFullDeserialization");
			ObjectReader.NativeFieldInfoPtr_bOldFormatDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "bOldFormatDetected");
			ObjectReader.NativeFieldInfoPtr_valTypeObjectIdTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "valTypeObjectIdTable");
			ObjectReader.NativeFieldInfoPtr_typeCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "typeCache");
			ObjectReader.NativeFieldInfoPtr_previousAssemblyString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "previousAssemblyString");
			ObjectReader.NativeFieldInfoPtr_previousName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "previousName");
			ObjectReader.NativeFieldInfoPtr_previousType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "previousType");
			ObjectReader.NativeMethodInfoPtr_get_ValueFixupStack_Private_get_SerStack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671835);
			ObjectReader.NativeMethodInfoPtr_get_TopObject_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671836);
			ObjectReader.NativeMethodInfoPtr_set_TopObject_Internal_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671837);
			ObjectReader.NativeMethodInfoPtr__ctor_Internal_Void_Stream_ISurrogateSelector_StreamingContext_InternalFE_SerializationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671838);
			ObjectReader.NativeMethodInfoPtr_Deserialize_Internal_Object_HeaderHandler___BinaryParser_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671839);
			ObjectReader.NativeMethodInfoPtr_HasSurrogate_Private_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671840);
			ObjectReader.NativeMethodInfoPtr_CheckSerializable_Private_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671841);
			ObjectReader.NativeMethodInfoPtr_InitFullDeserialization_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671842);
			ObjectReader.NativeMethodInfoPtr_CrossAppDomainArray_Internal_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671843);
			ObjectReader.NativeMethodInfoPtr_CreateReadObjectInfo_Internal_ReadObjectInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671844);
			ObjectReader.NativeMethodInfoPtr_CreateReadObjectInfo_Internal_ReadObjectInfo_Type_Il2CppStringArray_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671845);
			ObjectReader.NativeMethodInfoPtr_Parse_Internal_Void_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671846);
			ObjectReader.NativeMethodInfoPtr_ParseError_Private_Void_ParseRecord_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671847);
			ObjectReader.NativeMethodInfoPtr_ParseSerializedStreamHeader_Private_Void_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671848);
			ObjectReader.NativeMethodInfoPtr_ParseSerializedStreamHeaderEnd_Private_Void_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671849);
			ObjectReader.NativeMethodInfoPtr_ParseObject_Private_Void_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671850);
			ObjectReader.NativeMethodInfoPtr_ParseObjectEnd_Private_Void_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671851);
			ObjectReader.NativeMethodInfoPtr_ParseArray_Private_Void_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671852);
			ObjectReader.NativeMethodInfoPtr_NextRectangleMap_Private_Void_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671853);
			ObjectReader.NativeMethodInfoPtr_ParseArrayMember_Private_Void_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671854);
			ObjectReader.NativeMethodInfoPtr_ParseArrayMemberEnd_Private_Void_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671855);
			ObjectReader.NativeMethodInfoPtr_ParseMember_Private_Void_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671856);
			ObjectReader.NativeMethodInfoPtr_ParseMemberEnd_Private_Void_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671857);
			ObjectReader.NativeMethodInfoPtr_ParseString_Private_Void_ParseRecord_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671858);
			ObjectReader.NativeMethodInfoPtr_RegisterObject_Private_Void_Object_ParseRecord_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671859);
			ObjectReader.NativeMethodInfoPtr_RegisterObject_Private_Void_Object_ParseRecord_ParseRecord_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671860);
			ObjectReader.NativeMethodInfoPtr_GetId_Internal_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671861);
			ObjectReader.NativeMethodInfoPtr_Bind_Internal_Type_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671862);
			ObjectReader.NativeMethodInfoPtr_FastBindToType_Internal_Type_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671863);
			ObjectReader.NativeMethodInfoPtr_ResolveSimpleAssemblyName_Private_Static_Assembly_AssemblyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671864);
			ObjectReader.NativeMethodInfoPtr_GetSimplyNamedTypeFromAssembly_Private_Static_Void_Assembly_String_byref_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671865);
			ObjectReader.NativeMethodInfoPtr_GetType_Internal_Type_BinaryAssemblyInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671866);
			ObjectReader.NativeMethodInfoPtr_CheckTypeForwardedTo_Private_Static_Void_Assembly_Assembly_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, 100671867);
		}

		// Token: 0x06003F47 RID: 16199 RVA: 0x0000215C File Offset: 0x0000035C
		public ObjectReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06003F48 RID: 16200 RVA: 0x0015A1D8 File Offset: 0x001583D8
		// (set) Token: 0x06003F49 RID: 16201 RVA: 0x0015A20C File Offset: 0x0015840C
		public unsafe Stream m_stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06003F4A RID: 16202 RVA: 0x0015A234 File Offset: 0x00158434
		// (set) Token: 0x06003F4B RID: 16203 RVA: 0x0015A268 File Offset: 0x00158468
		public unsafe ISurrogateSelector m_surrogates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_surrogates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISurrogateSelector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_surrogates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06003F4C RID: 16204 RVA: 0x0015A290 File Offset: 0x00158490
		// (set) Token: 0x06003F4D RID: 16205 RVA: 0x0015A2C2 File Offset: 0x001584C2
		public StreamingContext m_context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_context);
				return new StreamingContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_context), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06003F4E RID: 16206 RVA: 0x0015A2F8 File Offset: 0x001584F8
		// (set) Token: 0x06003F4F RID: 16207 RVA: 0x0015A32C File Offset: 0x0015852C
		public unsafe ObjectManager m_objectManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_objectManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_objectManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06003F50 RID: 16208 RVA: 0x0015A354 File Offset: 0x00158554
		// (set) Token: 0x06003F51 RID: 16209 RVA: 0x0015A388 File Offset: 0x00158588
		public unsafe InternalFE formatterEnums
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_formatterEnums);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InternalFE>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_formatterEnums), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06003F52 RID: 16210 RVA: 0x0015A3B0 File Offset: 0x001585B0
		// (set) Token: 0x06003F53 RID: 16211 RVA: 0x0015A3E4 File Offset: 0x001585E4
		public unsafe SerializationBinder m_binder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_binder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationBinder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06003F54 RID: 16212 RVA: 0x0015A40C File Offset: 0x0015860C
		// (set) Token: 0x06003F55 RID: 16213 RVA: 0x0015A434 File Offset: 0x00158634
		public unsafe long topId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_topId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_topId)) = value;
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06003F56 RID: 16214 RVA: 0x0015A458 File Offset: 0x00158658
		// (set) Token: 0x06003F57 RID: 16215 RVA: 0x0015A480 File Offset: 0x00158680
		public unsafe bool bSimpleAssembly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_bSimpleAssembly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_bSimpleAssembly)) = value;
			}
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06003F58 RID: 16216 RVA: 0x0015A4A4 File Offset: 0x001586A4
		// (set) Token: 0x06003F59 RID: 16217 RVA: 0x0015A4D8 File Offset: 0x001586D8
		public unsafe Object handlerObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_handlerObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_handlerObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06003F5A RID: 16218 RVA: 0x0015A500 File Offset: 0x00158700
		// (set) Token: 0x06003F5B RID: 16219 RVA: 0x0015A534 File Offset: 0x00158734
		public unsafe Object m_topObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_topObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_topObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06003F5C RID: 16220 RVA: 0x0015A55C File Offset: 0x0015875C
		// (set) Token: 0x06003F5D RID: 16221 RVA: 0x0015A590 File Offset: 0x00158790
		public unsafe Il2CppReferenceArray<Header> headers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_headers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Header>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_headers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06003F5E RID: 16222 RVA: 0x0015A5B8 File Offset: 0x001587B8
		// (set) Token: 0x06003F5F RID: 16223 RVA: 0x0015A5EC File Offset: 0x001587EC
		public unsafe HeaderHandler handler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_handler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HeaderHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_handler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06003F60 RID: 16224 RVA: 0x0015A614 File Offset: 0x00158814
		// (set) Token: 0x06003F61 RID: 16225 RVA: 0x0015A648 File Offset: 0x00158848
		public unsafe SerObjectInfoInit serObjectInfoInit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_serObjectInfoInit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerObjectInfoInit>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_serObjectInfoInit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x06003F62 RID: 16226 RVA: 0x0015A670 File Offset: 0x00158870
		// (set) Token: 0x06003F63 RID: 16227 RVA: 0x0015A6A4 File Offset: 0x001588A4
		public unsafe IFormatterConverter m_formatterConverter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_formatterConverter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IFormatterConverter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_m_formatterConverter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06003F64 RID: 16228 RVA: 0x0015A6CC File Offset: 0x001588CC
		// (set) Token: 0x06003F65 RID: 16229 RVA: 0x0015A700 File Offset: 0x00158900
		public unsafe SerStack stack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_stack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_stack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x06003F66 RID: 16230 RVA: 0x0015A728 File Offset: 0x00158928
		// (set) Token: 0x06003F67 RID: 16231 RVA: 0x0015A75C File Offset: 0x0015895C
		public unsafe SerStack valueFixupStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_valueFixupStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_valueFixupStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06003F68 RID: 16232 RVA: 0x0015A784 File Offset: 0x00158984
		// (set) Token: 0x06003F69 RID: 16233 RVA: 0x0015A7B8 File Offset: 0x001589B8
		public unsafe Il2CppReferenceArray<Object> crossAppDomainArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_crossAppDomainArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_crossAppDomainArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06003F6A RID: 16234 RVA: 0x0015A7E0 File Offset: 0x001589E0
		// (set) Token: 0x06003F6B RID: 16235 RVA: 0x0015A808 File Offset: 0x00158A08
		public unsafe bool bFullDeserialization
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_bFullDeserialization);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_bFullDeserialization)) = value;
			}
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06003F6C RID: 16236 RVA: 0x0015A82C File Offset: 0x00158A2C
		// (set) Token: 0x06003F6D RID: 16237 RVA: 0x0015A854 File Offset: 0x00158A54
		public unsafe bool bOldFormatDetected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_bOldFormatDetected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_bOldFormatDetected)) = value;
			}
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06003F6E RID: 16238 RVA: 0x0015A878 File Offset: 0x00158A78
		// (set) Token: 0x06003F6F RID: 16239 RVA: 0x0015A8AC File Offset: 0x00158AAC
		public unsafe IntSizedArray valTypeObjectIdTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_valTypeObjectIdTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IntSizedArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_valTypeObjectIdTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06003F70 RID: 16240 RVA: 0x0015A8D4 File Offset: 0x00158AD4
		// (set) Token: 0x06003F71 RID: 16241 RVA: 0x0015A908 File Offset: 0x00158B08
		public unsafe NameCache typeCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_typeCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NameCache>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_typeCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06003F72 RID: 16242 RVA: 0x0015A930 File Offset: 0x00158B30
		// (set) Token: 0x06003F73 RID: 16243 RVA: 0x0015A959 File Offset: 0x00158B59
		public unsafe string previousAssemblyString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_previousAssemblyString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_previousAssemblyString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06003F74 RID: 16244 RVA: 0x0015A980 File Offset: 0x00158B80
		// (set) Token: 0x06003F75 RID: 16245 RVA: 0x0015A9A9 File Offset: 0x00158BA9
		public unsafe string previousName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_previousName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_previousName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x06003F76 RID: 16246 RVA: 0x0015A9D0 File Offset: 0x00158BD0
		// (set) Token: 0x06003F77 RID: 16247 RVA: 0x0015AA04 File Offset: 0x00158C04
		public unsafe Type previousType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_previousType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.NativeFieldInfoPtr_previousType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003533 RID: 13619
		private static readonly IntPtr NativeFieldInfoPtr_m_stream;

		// Token: 0x04003534 RID: 13620
		private static readonly IntPtr NativeFieldInfoPtr_m_surrogates;

		// Token: 0x04003535 RID: 13621
		private static readonly IntPtr NativeFieldInfoPtr_m_context;

		// Token: 0x04003536 RID: 13622
		private static readonly IntPtr NativeFieldInfoPtr_m_objectManager;

		// Token: 0x04003537 RID: 13623
		private static readonly IntPtr NativeFieldInfoPtr_formatterEnums;

		// Token: 0x04003538 RID: 13624
		private static readonly IntPtr NativeFieldInfoPtr_m_binder;

		// Token: 0x04003539 RID: 13625
		private static readonly IntPtr NativeFieldInfoPtr_topId;

		// Token: 0x0400353A RID: 13626
		private static readonly IntPtr NativeFieldInfoPtr_bSimpleAssembly;

		// Token: 0x0400353B RID: 13627
		private static readonly IntPtr NativeFieldInfoPtr_handlerObject;

		// Token: 0x0400353C RID: 13628
		private static readonly IntPtr NativeFieldInfoPtr_m_topObject;

		// Token: 0x0400353D RID: 13629
		private static readonly IntPtr NativeFieldInfoPtr_headers;

		// Token: 0x0400353E RID: 13630
		private static readonly IntPtr NativeFieldInfoPtr_handler;

		// Token: 0x0400353F RID: 13631
		private static readonly IntPtr NativeFieldInfoPtr_serObjectInfoInit;

		// Token: 0x04003540 RID: 13632
		private static readonly IntPtr NativeFieldInfoPtr_m_formatterConverter;

		// Token: 0x04003541 RID: 13633
		private static readonly IntPtr NativeFieldInfoPtr_stack;

		// Token: 0x04003542 RID: 13634
		private static readonly IntPtr NativeFieldInfoPtr_valueFixupStack;

		// Token: 0x04003543 RID: 13635
		private static readonly IntPtr NativeFieldInfoPtr_crossAppDomainArray;

		// Token: 0x04003544 RID: 13636
		private static readonly IntPtr NativeFieldInfoPtr_bFullDeserialization;

		// Token: 0x04003545 RID: 13637
		private static readonly IntPtr NativeFieldInfoPtr_bOldFormatDetected;

		// Token: 0x04003546 RID: 13638
		private static readonly IntPtr NativeFieldInfoPtr_valTypeObjectIdTable;

		// Token: 0x04003547 RID: 13639
		private static readonly IntPtr NativeFieldInfoPtr_typeCache;

		// Token: 0x04003548 RID: 13640
		private static readonly IntPtr NativeFieldInfoPtr_previousAssemblyString;

		// Token: 0x04003549 RID: 13641
		private static readonly IntPtr NativeFieldInfoPtr_previousName;

		// Token: 0x0400354A RID: 13642
		private static readonly IntPtr NativeFieldInfoPtr_previousType;

		// Token: 0x0400354B RID: 13643
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueFixupStack_Private_get_SerStack_0;

		// Token: 0x0400354C RID: 13644
		private static readonly IntPtr NativeMethodInfoPtr_get_TopObject_Internal_get_Object_0;

		// Token: 0x0400354D RID: 13645
		private static readonly IntPtr NativeMethodInfoPtr_set_TopObject_Internal_set_Void_Object_0;

		// Token: 0x0400354E RID: 13646
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Stream_ISurrogateSelector_StreamingContext_InternalFE_SerializationBinder_0;

		// Token: 0x0400354F RID: 13647
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Internal_Object_HeaderHandler___BinaryParser_Boolean_0;

		// Token: 0x04003550 RID: 13648
		private static readonly IntPtr NativeMethodInfoPtr_HasSurrogate_Private_Boolean_Type_0;

		// Token: 0x04003551 RID: 13649
		private static readonly IntPtr NativeMethodInfoPtr_CheckSerializable_Private_Void_Type_0;

		// Token: 0x04003552 RID: 13650
		private static readonly IntPtr NativeMethodInfoPtr_InitFullDeserialization_Private_Void_0;

		// Token: 0x04003553 RID: 13651
		private static readonly IntPtr NativeMethodInfoPtr_CrossAppDomainArray_Internal_Object_Int32_0;

		// Token: 0x04003554 RID: 13652
		private static readonly IntPtr NativeMethodInfoPtr_CreateReadObjectInfo_Internal_ReadObjectInfo_Type_0;

		// Token: 0x04003555 RID: 13653
		private static readonly IntPtr NativeMethodInfoPtr_CreateReadObjectInfo_Internal_ReadObjectInfo_Type_Il2CppStringArray_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04003556 RID: 13654
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Internal_Void_ParseRecord_0;

		// Token: 0x04003557 RID: 13655
		private static readonly IntPtr NativeMethodInfoPtr_ParseError_Private_Void_ParseRecord_ParseRecord_0;

		// Token: 0x04003558 RID: 13656
		private static readonly IntPtr NativeMethodInfoPtr_ParseSerializedStreamHeader_Private_Void_ParseRecord_0;

		// Token: 0x04003559 RID: 13657
		private static readonly IntPtr NativeMethodInfoPtr_ParseSerializedStreamHeaderEnd_Private_Void_ParseRecord_0;

		// Token: 0x0400355A RID: 13658
		private static readonly IntPtr NativeMethodInfoPtr_ParseObject_Private_Void_ParseRecord_0;

		// Token: 0x0400355B RID: 13659
		private static readonly IntPtr NativeMethodInfoPtr_ParseObjectEnd_Private_Void_ParseRecord_0;

		// Token: 0x0400355C RID: 13660
		private static readonly IntPtr NativeMethodInfoPtr_ParseArray_Private_Void_ParseRecord_0;

		// Token: 0x0400355D RID: 13661
		private static readonly IntPtr NativeMethodInfoPtr_NextRectangleMap_Private_Void_ParseRecord_0;

		// Token: 0x0400355E RID: 13662
		private static readonly IntPtr NativeMethodInfoPtr_ParseArrayMember_Private_Void_ParseRecord_0;

		// Token: 0x0400355F RID: 13663
		private static readonly IntPtr NativeMethodInfoPtr_ParseArrayMemberEnd_Private_Void_ParseRecord_0;

		// Token: 0x04003560 RID: 13664
		private static readonly IntPtr NativeMethodInfoPtr_ParseMember_Private_Void_ParseRecord_0;

		// Token: 0x04003561 RID: 13665
		private static readonly IntPtr NativeMethodInfoPtr_ParseMemberEnd_Private_Void_ParseRecord_0;

		// Token: 0x04003562 RID: 13666
		private static readonly IntPtr NativeMethodInfoPtr_ParseString_Private_Void_ParseRecord_ParseRecord_0;

		// Token: 0x04003563 RID: 13667
		private static readonly IntPtr NativeMethodInfoPtr_RegisterObject_Private_Void_Object_ParseRecord_ParseRecord_0;

		// Token: 0x04003564 RID: 13668
		private static readonly IntPtr NativeMethodInfoPtr_RegisterObject_Private_Void_Object_ParseRecord_ParseRecord_Boolean_0;

		// Token: 0x04003565 RID: 13669
		private static readonly IntPtr NativeMethodInfoPtr_GetId_Internal_Int64_Int64_0;

		// Token: 0x04003566 RID: 13670
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Internal_Type_String_String_0;

		// Token: 0x04003567 RID: 13671
		private static readonly IntPtr NativeMethodInfoPtr_FastBindToType_Internal_Type_String_String_0;

		// Token: 0x04003568 RID: 13672
		private static readonly IntPtr NativeMethodInfoPtr_ResolveSimpleAssemblyName_Private_Static_Assembly_AssemblyName_0;

		// Token: 0x04003569 RID: 13673
		private static readonly IntPtr NativeMethodInfoPtr_GetSimplyNamedTypeFromAssembly_Private_Static_Void_Assembly_String_byref_Type_0;

		// Token: 0x0400356A RID: 13674
		private static readonly IntPtr NativeMethodInfoPtr_GetType_Internal_Type_BinaryAssemblyInfo_String_0;

		// Token: 0x0400356B RID: 13675
		private static readonly IntPtr NativeMethodInfoPtr_CheckTypeForwardedTo_Private_Static_Void_Assembly_Assembly_Type_0;

		// Token: 0x02000508 RID: 1288
		public class TypeNAssembly : Object
		{
			// Token: 0x06003F78 RID: 16248 RVA: 0x0015AA2C File Offset: 0x00158C2C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TypeNAssembly()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectReader.TypeNAssembly>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.TypeNAssembly.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003F79 RID: 16249 RVA: 0x0015AA78 File Offset: 0x00158C78
			// Note: this type is marked as 'beforefieldinit'.
			static TypeNAssembly()
			{
				Il2CppClassPointerStore<ObjectReader.TypeNAssembly>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "TypeNAssembly");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectReader.TypeNAssembly>.NativeClassPtr);
				ObjectReader.TypeNAssembly.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader.TypeNAssembly>.NativeClassPtr, "type");
				ObjectReader.TypeNAssembly.NativeFieldInfoPtr_assemblyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader.TypeNAssembly>.NativeClassPtr, "assemblyName");
				ObjectReader.TypeNAssembly.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader.TypeNAssembly>.NativeClassPtr, 100671868);
			}

			// Token: 0x06003F7A RID: 16250 RVA: 0x0000215C File Offset: 0x0000035C
			public TypeNAssembly(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000F04 RID: 3844
			// (get) Token: 0x06003F7B RID: 16251 RVA: 0x0015AAE0 File Offset: 0x00158CE0
			// (set) Token: 0x06003F7C RID: 16252 RVA: 0x0015AB14 File Offset: 0x00158D14
			public unsafe Type type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.TypeNAssembly.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.TypeNAssembly.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000F05 RID: 3845
			// (get) Token: 0x06003F7D RID: 16253 RVA: 0x0015AB3C File Offset: 0x00158D3C
			// (set) Token: 0x06003F7E RID: 16254 RVA: 0x0015AB65 File Offset: 0x00158D65
			public unsafe string assemblyName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.TypeNAssembly.NativeFieldInfoPtr_assemblyName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.TypeNAssembly.NativeFieldInfoPtr_assemblyName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400356C RID: 13676
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x0400356D RID: 13677
			private static readonly IntPtr NativeFieldInfoPtr_assemblyName;

			// Token: 0x0400356E RID: 13678
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000509 RID: 1289
		public sealed class TopLevelAssemblyTypeResolver : Object
		{
			// Token: 0x06003F7F RID: 16255 RVA: 0x0015AB8C File Offset: 0x00158D8C
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TopLevelAssemblyTypeResolver(Assembly topLevelAssembly)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectReader.TopLevelAssemblyTypeResolver>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(topLevelAssembly);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.TopLevelAssemblyTypeResolver.NativeMethodInfoPtr__ctor_Public_Void_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06003F80 RID: 16256 RVA: 0x0015ABF0 File Offset: 0x00158DF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331586, XrefRangeEnd = 1331588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Type ResolveType(Assembly assembly, string simpleTypeName, bool ignoreCase)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(simpleTypeName);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectReader.TopLevelAssemblyTypeResolver.NativeMethodInfoPtr_ResolveType_Public_Type_Assembly_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}

			// Token: 0x06003F81 RID: 16257 RVA: 0x0015AC88 File Offset: 0x00158E88
			// Note: this type is marked as 'beforefieldinit'.
			static TopLevelAssemblyTypeResolver()
			{
				Il2CppClassPointerStore<ObjectReader.TopLevelAssemblyTypeResolver>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObjectReader>.NativeClassPtr, "TopLevelAssemblyTypeResolver");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectReader.TopLevelAssemblyTypeResolver>.NativeClassPtr);
				ObjectReader.TopLevelAssemblyTypeResolver.NativeFieldInfoPtr_m_topLevelAssembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectReader.TopLevelAssemblyTypeResolver>.NativeClassPtr, "m_topLevelAssembly");
				ObjectReader.TopLevelAssemblyTypeResolver.NativeMethodInfoPtr__ctor_Public_Void_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader.TopLevelAssemblyTypeResolver>.NativeClassPtr, 100671869);
				ObjectReader.TopLevelAssemblyTypeResolver.NativeMethodInfoPtr_ResolveType_Public_Type_Assembly_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectReader.TopLevelAssemblyTypeResolver>.NativeClassPtr, 100671870);
			}

			// Token: 0x06003F82 RID: 16258 RVA: 0x0000215C File Offset: 0x0000035C
			public TopLevelAssemblyTypeResolver(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000F06 RID: 3846
			// (get) Token: 0x06003F83 RID: 16259 RVA: 0x0015ACF0 File Offset: 0x00158EF0
			// (set) Token: 0x06003F84 RID: 16260 RVA: 0x0015AD24 File Offset: 0x00158F24
			public unsafe Assembly m_topLevelAssembly
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.TopLevelAssemblyTypeResolver.NativeFieldInfoPtr_m_topLevelAssembly);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectReader.TopLevelAssemblyTypeResolver.NativeFieldInfoPtr_m_topLevelAssembly), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400356F RID: 13679
			private static readonly IntPtr NativeFieldInfoPtr_m_topLevelAssembly;

			// Token: 0x04003570 RID: 13680
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Assembly_0;

			// Token: 0x04003571 RID: 13681
			private static readonly IntPtr NativeMethodInfoPtr_ResolveType_Public_Type_Assembly_String_Boolean_0;
		}
	}
}
