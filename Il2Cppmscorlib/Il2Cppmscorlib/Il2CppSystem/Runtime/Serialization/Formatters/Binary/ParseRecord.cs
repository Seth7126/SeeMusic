using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200050C RID: 1292
	public sealed class ParseRecord : Object
	{
		// Token: 0x06004032 RID: 16434 RVA: 0x0015E744 File Offset: 0x0015C944
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseRecord()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRecord.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004033 RID: 16435 RVA: 0x0015E790 File Offset: 0x0015C990
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1333699, RefRangeEnd = 1333706, XrefRangeStart = 1333681, XrefRangeEnd = 1333699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRecord.NativeMethodInfoPtr_Init_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004034 RID: 16436 RVA: 0x0015E7D4 File Offset: 0x0015C9D4
		// Note: this type is marked as 'beforefieldinit'.
		static ParseRecord()
		{
			Il2CppClassPointerStore<ParseRecord>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "ParseRecord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr);
			ParseRecord.NativeFieldInfoPtr_parseRecordIdCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "parseRecordIdCount");
			ParseRecord.NativeFieldInfoPtr_PRparseTypeEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRparseTypeEnum");
			ParseRecord.NativeFieldInfoPtr_PRobjectTypeEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRobjectTypeEnum");
			ParseRecord.NativeFieldInfoPtr_PRarrayTypeEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRarrayTypeEnum");
			ParseRecord.NativeFieldInfoPtr_PRmemberTypeEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRmemberTypeEnum");
			ParseRecord.NativeFieldInfoPtr_PRmemberValueEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRmemberValueEnum");
			ParseRecord.NativeFieldInfoPtr_PRobjectPositionEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRobjectPositionEnum");
			ParseRecord.NativeFieldInfoPtr_PRname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRname");
			ParseRecord.NativeFieldInfoPtr_PRvalue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRvalue");
			ParseRecord.NativeFieldInfoPtr_PRvarValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRvarValue");
			ParseRecord.NativeFieldInfoPtr_PRkeyDt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRkeyDt");
			ParseRecord.NativeFieldInfoPtr_PRdtType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRdtType");
			ParseRecord.NativeFieldInfoPtr_PRdtTypeCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRdtTypeCode");
			ParseRecord.NativeFieldInfoPtr_PRisEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRisEnum");
			ParseRecord.NativeFieldInfoPtr_PRobjectId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRobjectId");
			ParseRecord.NativeFieldInfoPtr_PRidRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRidRef");
			ParseRecord.NativeFieldInfoPtr_PRarrayElementTypeString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRarrayElementTypeString");
			ParseRecord.NativeFieldInfoPtr_PRarrayElementType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRarrayElementType");
			ParseRecord.NativeFieldInfoPtr_PRisArrayVariant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRisArrayVariant");
			ParseRecord.NativeFieldInfoPtr_PRarrayElementTypeCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRarrayElementTypeCode");
			ParseRecord.NativeFieldInfoPtr_PRrank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRrank");
			ParseRecord.NativeFieldInfoPtr_PRlengthA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRlengthA");
			ParseRecord.NativeFieldInfoPtr_PRpositionA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRpositionA");
			ParseRecord.NativeFieldInfoPtr_PRlowerBoundA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRlowerBoundA");
			ParseRecord.NativeFieldInfoPtr_PRupperBoundA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRupperBoundA");
			ParseRecord.NativeFieldInfoPtr_PRindexMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRindexMap");
			ParseRecord.NativeFieldInfoPtr_PRmemberIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRmemberIndex");
			ParseRecord.NativeFieldInfoPtr_PRlinearlength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRlinearlength");
			ParseRecord.NativeFieldInfoPtr_PRrectangularMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRrectangularMap");
			ParseRecord.NativeFieldInfoPtr_PRisLowerBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRisLowerBound");
			ParseRecord.NativeFieldInfoPtr_PRtopId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRtopId");
			ParseRecord.NativeFieldInfoPtr_PRheaderId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRheaderId");
			ParseRecord.NativeFieldInfoPtr_PRobjectInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRobjectInfo");
			ParseRecord.NativeFieldInfoPtr_PRisValueTypeFixup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRisValueTypeFixup");
			ParseRecord.NativeFieldInfoPtr_PRnewObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRnewObj");
			ParseRecord.NativeFieldInfoPtr_PRobjectA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRobjectA");
			ParseRecord.NativeFieldInfoPtr_PRprimitiveArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRprimitiveArray");
			ParseRecord.NativeFieldInfoPtr_PRisRegistered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRisRegistered");
			ParseRecord.NativeFieldInfoPtr_PRmemberData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRmemberData");
			ParseRecord.NativeFieldInfoPtr_PRsi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRsi");
			ParseRecord.NativeFieldInfoPtr_PRnullCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, "PRnullCount");
			ParseRecord.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, 100671949);
			ParseRecord.NativeMethodInfoPtr_Init_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRecord>.NativeClassPtr, 100671950);
		}

		// Token: 0x06004035 RID: 16437 RVA: 0x0000215C File Offset: 0x0000035C
		public ParseRecord(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06004036 RID: 16438 RVA: 0x0015EB60 File Offset: 0x0015CD60
		// (set) Token: 0x06004037 RID: 16439 RVA: 0x0015EB7E File Offset: 0x0015CD7E
		public unsafe static int parseRecordIdCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ParseRecord.NativeFieldInfoPtr_parseRecordIdCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseRecord.NativeFieldInfoPtr_parseRecordIdCount, (void*)(&value));
			}
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06004038 RID: 16440 RVA: 0x0015EB90 File Offset: 0x0015CD90
		// (set) Token: 0x06004039 RID: 16441 RVA: 0x0015EBB8 File Offset: 0x0015CDB8
		public unsafe InternalParseTypeE PRparseTypeEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRparseTypeEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRparseTypeEnum)) = value;
			}
		}

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x0600403A RID: 16442 RVA: 0x0015EBDC File Offset: 0x0015CDDC
		// (set) Token: 0x0600403B RID: 16443 RVA: 0x0015EC04 File Offset: 0x0015CE04
		public unsafe InternalObjectTypeE PRobjectTypeEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRobjectTypeEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRobjectTypeEnum)) = value;
			}
		}

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x0600403C RID: 16444 RVA: 0x0015EC28 File Offset: 0x0015CE28
		// (set) Token: 0x0600403D RID: 16445 RVA: 0x0015EC50 File Offset: 0x0015CE50
		public unsafe InternalArrayTypeE PRarrayTypeEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRarrayTypeEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRarrayTypeEnum)) = value;
			}
		}

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x0600403E RID: 16446 RVA: 0x0015EC74 File Offset: 0x0015CE74
		// (set) Token: 0x0600403F RID: 16447 RVA: 0x0015EC9C File Offset: 0x0015CE9C
		public unsafe InternalMemberTypeE PRmemberTypeEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRmemberTypeEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRmemberTypeEnum)) = value;
			}
		}

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06004040 RID: 16448 RVA: 0x0015ECC0 File Offset: 0x0015CEC0
		// (set) Token: 0x06004041 RID: 16449 RVA: 0x0015ECE8 File Offset: 0x0015CEE8
		public unsafe InternalMemberValueE PRmemberValueEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRmemberValueEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRmemberValueEnum)) = value;
			}
		}

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06004042 RID: 16450 RVA: 0x0015ED0C File Offset: 0x0015CF0C
		// (set) Token: 0x06004043 RID: 16451 RVA: 0x0015ED34 File Offset: 0x0015CF34
		public unsafe InternalObjectPositionE PRobjectPositionEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRobjectPositionEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRobjectPositionEnum)) = value;
			}
		}

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06004044 RID: 16452 RVA: 0x0015ED58 File Offset: 0x0015CF58
		// (set) Token: 0x06004045 RID: 16453 RVA: 0x0015ED81 File Offset: 0x0015CF81
		public unsafe string PRname
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRname);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRname), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06004046 RID: 16454 RVA: 0x0015EDA8 File Offset: 0x0015CFA8
		// (set) Token: 0x06004047 RID: 16455 RVA: 0x0015EDD1 File Offset: 0x0015CFD1
		public unsafe string PRvalue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRvalue);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRvalue), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06004048 RID: 16456 RVA: 0x0015EDF8 File Offset: 0x0015CFF8
		// (set) Token: 0x06004049 RID: 16457 RVA: 0x0015EE2C File Offset: 0x0015D02C
		public unsafe Object PRvarValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRvarValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRvarValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x0600404A RID: 16458 RVA: 0x0015EE54 File Offset: 0x0015D054
		// (set) Token: 0x0600404B RID: 16459 RVA: 0x0015EE7D File Offset: 0x0015D07D
		public unsafe string PRkeyDt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRkeyDt);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRkeyDt), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x0600404C RID: 16460 RVA: 0x0015EEA4 File Offset: 0x0015D0A4
		// (set) Token: 0x0600404D RID: 16461 RVA: 0x0015EED8 File Offset: 0x0015D0D8
		public unsafe Type PRdtType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRdtType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRdtType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x0600404E RID: 16462 RVA: 0x0015EF00 File Offset: 0x0015D100
		// (set) Token: 0x0600404F RID: 16463 RVA: 0x0015EF28 File Offset: 0x0015D128
		public unsafe InternalPrimitiveTypeE PRdtTypeCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRdtTypeCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRdtTypeCode)) = value;
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06004050 RID: 16464 RVA: 0x0015EF4C File Offset: 0x0015D14C
		// (set) Token: 0x06004051 RID: 16465 RVA: 0x0015EF74 File Offset: 0x0015D174
		public unsafe bool PRisEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRisEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRisEnum)) = value;
			}
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06004052 RID: 16466 RVA: 0x0015EF98 File Offset: 0x0015D198
		// (set) Token: 0x06004053 RID: 16467 RVA: 0x0015EFC0 File Offset: 0x0015D1C0
		public unsafe long PRobjectId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRobjectId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRobjectId)) = value;
			}
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06004054 RID: 16468 RVA: 0x0015EFE4 File Offset: 0x0015D1E4
		// (set) Token: 0x06004055 RID: 16469 RVA: 0x0015F00C File Offset: 0x0015D20C
		public unsafe long PRidRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRidRef);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRidRef)) = value;
			}
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06004056 RID: 16470 RVA: 0x0015F030 File Offset: 0x0015D230
		// (set) Token: 0x06004057 RID: 16471 RVA: 0x0015F059 File Offset: 0x0015D259
		public unsafe string PRarrayElementTypeString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRarrayElementTypeString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRarrayElementTypeString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06004058 RID: 16472 RVA: 0x0015F080 File Offset: 0x0015D280
		// (set) Token: 0x06004059 RID: 16473 RVA: 0x0015F0B4 File Offset: 0x0015D2B4
		public unsafe Type PRarrayElementType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRarrayElementType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRarrayElementType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x0600405A RID: 16474 RVA: 0x0015F0DC File Offset: 0x0015D2DC
		// (set) Token: 0x0600405B RID: 16475 RVA: 0x0015F104 File Offset: 0x0015D304
		public unsafe bool PRisArrayVariant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRisArrayVariant);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRisArrayVariant)) = value;
			}
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x0600405C RID: 16476 RVA: 0x0015F128 File Offset: 0x0015D328
		// (set) Token: 0x0600405D RID: 16477 RVA: 0x0015F150 File Offset: 0x0015D350
		public unsafe InternalPrimitiveTypeE PRarrayElementTypeCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRarrayElementTypeCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRarrayElementTypeCode)) = value;
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x0600405E RID: 16478 RVA: 0x0015F174 File Offset: 0x0015D374
		// (set) Token: 0x0600405F RID: 16479 RVA: 0x0015F19C File Offset: 0x0015D39C
		public unsafe int PRrank
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRrank);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRrank)) = value;
			}
		}

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06004060 RID: 16480 RVA: 0x0015F1C0 File Offset: 0x0015D3C0
		// (set) Token: 0x06004061 RID: 16481 RVA: 0x0015F1F4 File Offset: 0x0015D3F4
		public unsafe Il2CppStructArray<int> PRlengthA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRlengthA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRlengthA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x06004062 RID: 16482 RVA: 0x0015F21C File Offset: 0x0015D41C
		// (set) Token: 0x06004063 RID: 16483 RVA: 0x0015F250 File Offset: 0x0015D450
		public unsafe Il2CppStructArray<int> PRpositionA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRpositionA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRpositionA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x06004064 RID: 16484 RVA: 0x0015F278 File Offset: 0x0015D478
		// (set) Token: 0x06004065 RID: 16485 RVA: 0x0015F2AC File Offset: 0x0015D4AC
		public unsafe Il2CppStructArray<int> PRlowerBoundA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRlowerBoundA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRlowerBoundA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06004066 RID: 16486 RVA: 0x0015F2D4 File Offset: 0x0015D4D4
		// (set) Token: 0x06004067 RID: 16487 RVA: 0x0015F308 File Offset: 0x0015D508
		public unsafe Il2CppStructArray<int> PRupperBoundA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRupperBoundA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRupperBoundA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06004068 RID: 16488 RVA: 0x0015F330 File Offset: 0x0015D530
		// (set) Token: 0x06004069 RID: 16489 RVA: 0x0015F364 File Offset: 0x0015D564
		public unsafe Il2CppStructArray<int> PRindexMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRindexMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRindexMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x0600406A RID: 16490 RVA: 0x0015F38C File Offset: 0x0015D58C
		// (set) Token: 0x0600406B RID: 16491 RVA: 0x0015F3B4 File Offset: 0x0015D5B4
		public unsafe int PRmemberIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRmemberIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRmemberIndex)) = value;
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x0600406C RID: 16492 RVA: 0x0015F3D8 File Offset: 0x0015D5D8
		// (set) Token: 0x0600406D RID: 16493 RVA: 0x0015F400 File Offset: 0x0015D600
		public unsafe int PRlinearlength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRlinearlength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRlinearlength)) = value;
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x0600406E RID: 16494 RVA: 0x0015F424 File Offset: 0x0015D624
		// (set) Token: 0x0600406F RID: 16495 RVA: 0x0015F458 File Offset: 0x0015D658
		public unsafe Il2CppStructArray<int> PRrectangularMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRrectangularMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRrectangularMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06004070 RID: 16496 RVA: 0x0015F480 File Offset: 0x0015D680
		// (set) Token: 0x06004071 RID: 16497 RVA: 0x0015F4A8 File Offset: 0x0015D6A8
		public unsafe bool PRisLowerBound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRisLowerBound);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRisLowerBound)) = value;
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06004072 RID: 16498 RVA: 0x0015F4CC File Offset: 0x0015D6CC
		// (set) Token: 0x06004073 RID: 16499 RVA: 0x0015F4F4 File Offset: 0x0015D6F4
		public unsafe long PRtopId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRtopId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRtopId)) = value;
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06004074 RID: 16500 RVA: 0x0015F518 File Offset: 0x0015D718
		// (set) Token: 0x06004075 RID: 16501 RVA: 0x0015F540 File Offset: 0x0015D740
		public unsafe long PRheaderId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRheaderId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRheaderId)) = value;
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06004076 RID: 16502 RVA: 0x0015F564 File Offset: 0x0015D764
		// (set) Token: 0x06004077 RID: 16503 RVA: 0x0015F598 File Offset: 0x0015D798
		public unsafe ReadObjectInfo PRobjectInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRobjectInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadObjectInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRobjectInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06004078 RID: 16504 RVA: 0x0015F5C0 File Offset: 0x0015D7C0
		// (set) Token: 0x06004079 RID: 16505 RVA: 0x0015F5E8 File Offset: 0x0015D7E8
		public unsafe bool PRisValueTypeFixup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRisValueTypeFixup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRisValueTypeFixup)) = value;
			}
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x0600407A RID: 16506 RVA: 0x0015F60C File Offset: 0x0015D80C
		// (set) Token: 0x0600407B RID: 16507 RVA: 0x0015F640 File Offset: 0x0015D840
		public unsafe Object PRnewObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRnewObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRnewObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x0600407C RID: 16508 RVA: 0x0015F668 File Offset: 0x0015D868
		// (set) Token: 0x0600407D RID: 16509 RVA: 0x0015F69C File Offset: 0x0015D89C
		public unsafe Il2CppReferenceArray<Object> PRobjectA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRobjectA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRobjectA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x0600407E RID: 16510 RVA: 0x0015F6C4 File Offset: 0x0015D8C4
		// (set) Token: 0x0600407F RID: 16511 RVA: 0x0015F6F8 File Offset: 0x0015D8F8
		public unsafe PrimitiveArray PRprimitiveArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRprimitiveArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrimitiveArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRprimitiveArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06004080 RID: 16512 RVA: 0x0015F720 File Offset: 0x0015D920
		// (set) Token: 0x06004081 RID: 16513 RVA: 0x0015F748 File Offset: 0x0015D948
		public unsafe bool PRisRegistered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRisRegistered);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRisRegistered)) = value;
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06004082 RID: 16514 RVA: 0x0015F76C File Offset: 0x0015D96C
		// (set) Token: 0x06004083 RID: 16515 RVA: 0x0015F7A0 File Offset: 0x0015D9A0
		public unsafe Il2CppReferenceArray<Object> PRmemberData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRmemberData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRmemberData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06004084 RID: 16516 RVA: 0x0015F7C8 File Offset: 0x0015D9C8
		// (set) Token: 0x06004085 RID: 16517 RVA: 0x0015F7FC File Offset: 0x0015D9FC
		public unsafe SerializationInfo PRsi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRsi);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRsi), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06004086 RID: 16518 RVA: 0x0015F824 File Offset: 0x0015DA24
		// (set) Token: 0x06004087 RID: 16519 RVA: 0x0015F84C File Offset: 0x0015DA4C
		public unsafe int PRnullCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRnullCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRecord.NativeFieldInfoPtr_PRnullCount)) = value;
			}
		}

		// Token: 0x040035ED RID: 13805
		private static readonly IntPtr NativeFieldInfoPtr_parseRecordIdCount;

		// Token: 0x040035EE RID: 13806
		private static readonly IntPtr NativeFieldInfoPtr_PRparseTypeEnum;

		// Token: 0x040035EF RID: 13807
		private static readonly IntPtr NativeFieldInfoPtr_PRobjectTypeEnum;

		// Token: 0x040035F0 RID: 13808
		private static readonly IntPtr NativeFieldInfoPtr_PRarrayTypeEnum;

		// Token: 0x040035F1 RID: 13809
		private static readonly IntPtr NativeFieldInfoPtr_PRmemberTypeEnum;

		// Token: 0x040035F2 RID: 13810
		private static readonly IntPtr NativeFieldInfoPtr_PRmemberValueEnum;

		// Token: 0x040035F3 RID: 13811
		private static readonly IntPtr NativeFieldInfoPtr_PRobjectPositionEnum;

		// Token: 0x040035F4 RID: 13812
		private static readonly IntPtr NativeFieldInfoPtr_PRname;

		// Token: 0x040035F5 RID: 13813
		private static readonly IntPtr NativeFieldInfoPtr_PRvalue;

		// Token: 0x040035F6 RID: 13814
		private static readonly IntPtr NativeFieldInfoPtr_PRvarValue;

		// Token: 0x040035F7 RID: 13815
		private static readonly IntPtr NativeFieldInfoPtr_PRkeyDt;

		// Token: 0x040035F8 RID: 13816
		private static readonly IntPtr NativeFieldInfoPtr_PRdtType;

		// Token: 0x040035F9 RID: 13817
		private static readonly IntPtr NativeFieldInfoPtr_PRdtTypeCode;

		// Token: 0x040035FA RID: 13818
		private static readonly IntPtr NativeFieldInfoPtr_PRisEnum;

		// Token: 0x040035FB RID: 13819
		private static readonly IntPtr NativeFieldInfoPtr_PRobjectId;

		// Token: 0x040035FC RID: 13820
		private static readonly IntPtr NativeFieldInfoPtr_PRidRef;

		// Token: 0x040035FD RID: 13821
		private static readonly IntPtr NativeFieldInfoPtr_PRarrayElementTypeString;

		// Token: 0x040035FE RID: 13822
		private static readonly IntPtr NativeFieldInfoPtr_PRarrayElementType;

		// Token: 0x040035FF RID: 13823
		private static readonly IntPtr NativeFieldInfoPtr_PRisArrayVariant;

		// Token: 0x04003600 RID: 13824
		private static readonly IntPtr NativeFieldInfoPtr_PRarrayElementTypeCode;

		// Token: 0x04003601 RID: 13825
		private static readonly IntPtr NativeFieldInfoPtr_PRrank;

		// Token: 0x04003602 RID: 13826
		private static readonly IntPtr NativeFieldInfoPtr_PRlengthA;

		// Token: 0x04003603 RID: 13827
		private static readonly IntPtr NativeFieldInfoPtr_PRpositionA;

		// Token: 0x04003604 RID: 13828
		private static readonly IntPtr NativeFieldInfoPtr_PRlowerBoundA;

		// Token: 0x04003605 RID: 13829
		private static readonly IntPtr NativeFieldInfoPtr_PRupperBoundA;

		// Token: 0x04003606 RID: 13830
		private static readonly IntPtr NativeFieldInfoPtr_PRindexMap;

		// Token: 0x04003607 RID: 13831
		private static readonly IntPtr NativeFieldInfoPtr_PRmemberIndex;

		// Token: 0x04003608 RID: 13832
		private static readonly IntPtr NativeFieldInfoPtr_PRlinearlength;

		// Token: 0x04003609 RID: 13833
		private static readonly IntPtr NativeFieldInfoPtr_PRrectangularMap;

		// Token: 0x0400360A RID: 13834
		private static readonly IntPtr NativeFieldInfoPtr_PRisLowerBound;

		// Token: 0x0400360B RID: 13835
		private static readonly IntPtr NativeFieldInfoPtr_PRtopId;

		// Token: 0x0400360C RID: 13836
		private static readonly IntPtr NativeFieldInfoPtr_PRheaderId;

		// Token: 0x0400360D RID: 13837
		private static readonly IntPtr NativeFieldInfoPtr_PRobjectInfo;

		// Token: 0x0400360E RID: 13838
		private static readonly IntPtr NativeFieldInfoPtr_PRisValueTypeFixup;

		// Token: 0x0400360F RID: 13839
		private static readonly IntPtr NativeFieldInfoPtr_PRnewObj;

		// Token: 0x04003610 RID: 13840
		private static readonly IntPtr NativeFieldInfoPtr_PRobjectA;

		// Token: 0x04003611 RID: 13841
		private static readonly IntPtr NativeFieldInfoPtr_PRprimitiveArray;

		// Token: 0x04003612 RID: 13842
		private static readonly IntPtr NativeFieldInfoPtr_PRisRegistered;

		// Token: 0x04003613 RID: 13843
		private static readonly IntPtr NativeFieldInfoPtr_PRmemberData;

		// Token: 0x04003614 RID: 13844
		private static readonly IntPtr NativeFieldInfoPtr_PRsi;

		// Token: 0x04003615 RID: 13845
		private static readonly IntPtr NativeFieldInfoPtr_PRnullCount;

		// Token: 0x04003616 RID: 13846
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04003617 RID: 13847
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_0;
	}
}
