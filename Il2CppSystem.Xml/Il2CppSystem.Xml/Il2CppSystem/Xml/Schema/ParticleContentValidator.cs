using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000170 RID: 368
	public sealed class ParticleContentValidator : ContentValidator
	{
		// Token: 0x06001C7C RID: 7292 RVA: 0x0009D3B8 File Offset: 0x0009B5B8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 524081, RefRangeEnd = 524086, XrefRangeStart = 524077, XrefRangeEnd = 524081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParticleContentValidator(XmlSchemaContentType contentType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref contentType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaContentType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x0009D418 File Offset: 0x0009B618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524086, XrefRangeEnd = 524090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParticleContentValidator(XmlSchemaContentType contentType, bool enableUpaCheck)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref contentType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enableUpaCheck;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaContentType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x0009D488 File Offset: 0x0009B688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524090, XrefRangeEnd = 524096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void InitValidation(ValidationState context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_InitValidation_Public_Virtual_Void_ValidationState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x0009D4E4 File Offset: 0x0009B6E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524096, XrefRangeEnd = 524102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_ValidateElement_Public_Virtual_Object_XmlQualifiedName_ValidationState_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x0009D580 File Offset: 0x0009B780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524102, XrefRangeEnd = 524108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CompleteValidation(ValidationState context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_CompleteValidation_Public_Virtual_Boolean_ValidationState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x0009D5E8 File Offset: 0x0009B7E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 524139, RefRangeEnd = 524143, XrefRangeStart = 524108, XrefRangeEnd = 524139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x0009D62C File Offset: 0x0009B82C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 524144, RefRangeEnd = 524151, XrefRangeStart = 524143, XrefRangeEnd = 524144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenGroup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_OpenGroup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x0009D670 File Offset: 0x0009B870
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 524157, RefRangeEnd = 524163, XrefRangeStart = 524151, XrefRangeEnd = 524157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CloseGroup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_CloseGroup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x0009D6B4 File Offset: 0x0009B8B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 524163, RefRangeEnd = 524164, XrefRangeStart = 524163, XrefRangeEnd = 524163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Exists(XmlQualifiedName name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_Exists_Public_Boolean_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x0009D71C File Offset: 0x0009B91C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 524172, RefRangeEnd = 524177, XrefRangeStart = 524164, XrefRangeEnd = 524172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddName(XmlQualifiedName name, Object particle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(particle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_AddName_Public_Void_XmlQualifiedName_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x0009D790 File Offset: 0x0009B990
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 524186, RefRangeEnd = 524188, XrefRangeStart = 524177, XrefRangeEnd = 524186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNamespaceList(NamespaceList namespaceList, Object particle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(namespaceList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(particle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_AddNamespaceList_Public_Void_NamespaceList_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x0009D804 File Offset: 0x0009BA04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 524191, RefRangeEnd = 524193, XrefRangeStart = 524188, XrefRangeEnd = 524191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddLeafNode(SyntaxTreeNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_AddLeafNode_Private_Void_SyntaxTreeNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x0009D860 File Offset: 0x0009BA60
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 524203, RefRangeEnd = 524207, XrefRangeStart = 524193, XrefRangeEnd = 524203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddChoice()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_AddChoice_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x0009D8A4 File Offset: 0x0009BAA4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 524217, RefRangeEnd = 524220, XrefRangeStart = 524207, XrefRangeEnd = 524217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddSequence()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_AddSequence_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x0009D8E8 File Offset: 0x0009BAE8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 524226, RefRangeEnd = 524234, XrefRangeStart = 524220, XrefRangeEnd = 524226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddStar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_AddStar_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x0009D92C File Offset: 0x0009BB2C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 524240, RefRangeEnd = 524246, XrefRangeStart = 524234, XrefRangeEnd = 524240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddPlus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_AddPlus_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x0009D970 File Offset: 0x0009BB70
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 524252, RefRangeEnd = 524259, XrefRangeStart = 524246, XrefRangeEnd = 524252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddQMark()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_AddQMark_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x0009D9B4 File Offset: 0x0009BBB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 524270, RefRangeEnd = 524271, XrefRangeStart = 524259, XrefRangeEnd = 524270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddLeafRange(Decimal min, Decimal max)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref min;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_AddLeafRange_Public_Void_Decimal_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x0009DA1C File Offset: 0x0009BC1C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 524275, RefRangeEnd = 524279, XrefRangeStart = 524271, XrefRangeEnd = 524275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Closure(InteriorNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_Closure_Private_Void_InteriorNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x0009DA78 File Offset: 0x0009BC78
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 524335, RefRangeEnd = 524339, XrefRangeStart = 524279, XrefRangeEnd = 524335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContentValidator Finish(bool useDFA)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref useDFA;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_Finish_Public_ContentValidator_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContentValidator>(intPtr3) : null;
			}
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x0009DAE0 File Offset: 0x0009BCE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524339, XrefRangeEnd = 524374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<BitSet> CalculateTotalFollowposForRangeNodes(BitSet firstpos, Il2CppReferenceArray<BitSet> followpos, out BitSet posWithRangeTerminals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(firstpos);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(followpos);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_CalculateTotalFollowposForRangeNodes_Private_Il2CppReferenceArray_1_BitSet_BitSet_Il2CppReferenceArray_1_BitSet_byref_BitSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			posWithRangeTerminals = ((intPtr4 == 0) ? null : new BitSet(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<BitSet>>(intPtr5) : null;
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x0009DB94 File Offset: 0x0009BD94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524374, XrefRangeEnd = 524384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckCMUPAWithLeafRangeNodes(BitSet curpos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(curpos);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_CheckCMUPAWithLeafRangeNodes_Private_Void_BitSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x0009DBF0 File Offset: 0x0009BDF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524384, XrefRangeEnd = 524409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BitSet GetApplicableMinMaxFollowPos(BitSet curpos, BitSet posWithRangeTerminals, Il2CppReferenceArray<BitSet> minmaxFollowPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(curpos);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(posWithRangeTerminals);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(minmaxFollowPos);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_GetApplicableMinMaxFollowPos_Private_BitSet_BitSet_BitSet_Il2CppReferenceArray_1_BitSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BitSet>(intPtr3) : null;
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x0009DC90 File Offset: 0x0009BE90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524409, XrefRangeEnd = 524412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckUniqueParticleAttribution(BitSet firstpos, Il2CppReferenceArray<BitSet> followpos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(firstpos);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(followpos);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_CheckUniqueParticleAttribution_Private_Void_BitSet_Il2CppReferenceArray_1_BitSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x0009DD04 File Offset: 0x0009BF04
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 524425, RefRangeEnd = 524429, XrefRangeStart = 524412, XrefRangeEnd = 524425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckUniqueParticleAttribution(BitSet curpos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(curpos);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_CheckUniqueParticleAttribution_Private_Void_BitSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x0009DD60 File Offset: 0x0009BF60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 524478, RefRangeEnd = 524479, XrefRangeStart = 524429, XrefRangeEnd = 524478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Il2CppStructArray<int>> BuildTransitionTable(BitSet firstpos, Il2CppReferenceArray<BitSet> followpos, int endMarkerPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(firstpos);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(followpos);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endMarkerPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleContentValidator.NativeMethodInfoPtr_BuildTransitionTable_Private_Il2CppReferenceArray_1_Il2CppStructArray_1_Int32_BitSet_Il2CppReferenceArray_1_BitSet_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<int>>>(intPtr3) : null;
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x0009DDF8 File Offset: 0x0009BFF8
		// Note: this type is marked as 'beforefieldinit'.
		static ParticleContentValidator()
		{
			Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "ParticleContentValidator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr);
			ParticleContentValidator.NativeFieldInfoPtr_symbols = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, "symbols");
			ParticleContentValidator.NativeFieldInfoPtr_positions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, "positions");
			ParticleContentValidator.NativeFieldInfoPtr_stack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, "stack");
			ParticleContentValidator.NativeFieldInfoPtr_contentNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, "contentNode");
			ParticleContentValidator.NativeFieldInfoPtr_isPartial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, "isPartial");
			ParticleContentValidator.NativeFieldInfoPtr_minMaxNodesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, "minMaxNodesCount");
			ParticleContentValidator.NativeFieldInfoPtr_enableUpaCheck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, "enableUpaCheck");
			ParticleContentValidator.NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaContentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667245);
			ParticleContentValidator.NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaContentType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667246);
			ParticleContentValidator.NativeMethodInfoPtr_InitValidation_Public_Virtual_Void_ValidationState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667247);
			ParticleContentValidator.NativeMethodInfoPtr_ValidateElement_Public_Virtual_Object_XmlQualifiedName_ValidationState_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667248);
			ParticleContentValidator.NativeMethodInfoPtr_CompleteValidation_Public_Virtual_Boolean_ValidationState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667249);
			ParticleContentValidator.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667250);
			ParticleContentValidator.NativeMethodInfoPtr_OpenGroup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667251);
			ParticleContentValidator.NativeMethodInfoPtr_CloseGroup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667252);
			ParticleContentValidator.NativeMethodInfoPtr_Exists_Public_Boolean_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667253);
			ParticleContentValidator.NativeMethodInfoPtr_AddName_Public_Void_XmlQualifiedName_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667254);
			ParticleContentValidator.NativeMethodInfoPtr_AddNamespaceList_Public_Void_NamespaceList_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667255);
			ParticleContentValidator.NativeMethodInfoPtr_AddLeafNode_Private_Void_SyntaxTreeNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667256);
			ParticleContentValidator.NativeMethodInfoPtr_AddChoice_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667257);
			ParticleContentValidator.NativeMethodInfoPtr_AddSequence_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667258);
			ParticleContentValidator.NativeMethodInfoPtr_AddStar_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667259);
			ParticleContentValidator.NativeMethodInfoPtr_AddPlus_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667260);
			ParticleContentValidator.NativeMethodInfoPtr_AddQMark_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667261);
			ParticleContentValidator.NativeMethodInfoPtr_AddLeafRange_Public_Void_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667262);
			ParticleContentValidator.NativeMethodInfoPtr_Closure_Private_Void_InteriorNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667263);
			ParticleContentValidator.NativeMethodInfoPtr_Finish_Public_ContentValidator_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667264);
			ParticleContentValidator.NativeMethodInfoPtr_CalculateTotalFollowposForRangeNodes_Private_Il2CppReferenceArray_1_BitSet_BitSet_Il2CppReferenceArray_1_BitSet_byref_BitSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667265);
			ParticleContentValidator.NativeMethodInfoPtr_CheckCMUPAWithLeafRangeNodes_Private_Void_BitSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667266);
			ParticleContentValidator.NativeMethodInfoPtr_GetApplicableMinMaxFollowPos_Private_BitSet_BitSet_BitSet_Il2CppReferenceArray_1_BitSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667267);
			ParticleContentValidator.NativeMethodInfoPtr_CheckUniqueParticleAttribution_Private_Void_BitSet_Il2CppReferenceArray_1_BitSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667268);
			ParticleContentValidator.NativeMethodInfoPtr_CheckUniqueParticleAttribution_Private_Void_BitSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667269);
			ParticleContentValidator.NativeMethodInfoPtr_BuildTransitionTable_Private_Il2CppReferenceArray_1_Il2CppStructArray_1_Int32_BitSet_Il2CppReferenceArray_1_BitSet_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleContentValidator>.NativeClassPtr, 100667270);
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x0009E0BC File Offset: 0x0009C2BC
		public ParticleContentValidator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06001C98 RID: 7320 RVA: 0x0009E0C8 File Offset: 0x0009C2C8
		// (set) Token: 0x06001C99 RID: 7321 RVA: 0x0009E0FC File Offset: 0x0009C2FC
		public unsafe SymbolsDictionary symbols
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_symbols);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SymbolsDictionary>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_symbols), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06001C9A RID: 7322 RVA: 0x0009E124 File Offset: 0x0009C324
		// (set) Token: 0x06001C9B RID: 7323 RVA: 0x0009E158 File Offset: 0x0009C358
		public unsafe Positions positions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_positions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Positions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_positions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06001C9C RID: 7324 RVA: 0x0009E180 File Offset: 0x0009C380
		// (set) Token: 0x06001C9D RID: 7325 RVA: 0x0009E1B4 File Offset: 0x0009C3B4
		public unsafe Stack stack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_stack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_stack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06001C9E RID: 7326 RVA: 0x0009E1DC File Offset: 0x0009C3DC
		// (set) Token: 0x06001C9F RID: 7327 RVA: 0x0009E210 File Offset: 0x0009C410
		public unsafe SyntaxTreeNode contentNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_contentNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SyntaxTreeNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_contentNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x0009E238 File Offset: 0x0009C438
		// (set) Token: 0x06001CA1 RID: 7329 RVA: 0x0009E260 File Offset: 0x0009C460
		public unsafe bool isPartial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_isPartial);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_isPartial)) = value;
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x0009E284 File Offset: 0x0009C484
		// (set) Token: 0x06001CA3 RID: 7331 RVA: 0x0009E2AC File Offset: 0x0009C4AC
		public unsafe int minMaxNodesCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_minMaxNodesCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_minMaxNodesCount)) = value;
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06001CA4 RID: 7332 RVA: 0x0009E2D0 File Offset: 0x0009C4D0
		// (set) Token: 0x06001CA5 RID: 7333 RVA: 0x0009E2F8 File Offset: 0x0009C4F8
		public unsafe bool enableUpaCheck
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_enableUpaCheck);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleContentValidator.NativeFieldInfoPtr_enableUpaCheck)) = value;
			}
		}

		// Token: 0x040016D6 RID: 5846
		private static readonly IntPtr NativeFieldInfoPtr_symbols;

		// Token: 0x040016D7 RID: 5847
		private static readonly IntPtr NativeFieldInfoPtr_positions;

		// Token: 0x040016D8 RID: 5848
		private static readonly IntPtr NativeFieldInfoPtr_stack;

		// Token: 0x040016D9 RID: 5849
		private static readonly IntPtr NativeFieldInfoPtr_contentNode;

		// Token: 0x040016DA RID: 5850
		private static readonly IntPtr NativeFieldInfoPtr_isPartial;

		// Token: 0x040016DB RID: 5851
		private static readonly IntPtr NativeFieldInfoPtr_minMaxNodesCount;

		// Token: 0x040016DC RID: 5852
		private static readonly IntPtr NativeFieldInfoPtr_enableUpaCheck;

		// Token: 0x040016DD RID: 5853
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaContentType_0;

		// Token: 0x040016DE RID: 5854
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaContentType_Boolean_0;

		// Token: 0x040016DF RID: 5855
		private static readonly IntPtr NativeMethodInfoPtr_InitValidation_Public_Virtual_Void_ValidationState_0;

		// Token: 0x040016E0 RID: 5856
		private static readonly IntPtr NativeMethodInfoPtr_ValidateElement_Public_Virtual_Object_XmlQualifiedName_ValidationState_byref_Int32_0;

		// Token: 0x040016E1 RID: 5857
		private static readonly IntPtr NativeMethodInfoPtr_CompleteValidation_Public_Virtual_Boolean_ValidationState_0;

		// Token: 0x040016E2 RID: 5858
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x040016E3 RID: 5859
		private static readonly IntPtr NativeMethodInfoPtr_OpenGroup_Public_Void_0;

		// Token: 0x040016E4 RID: 5860
		private static readonly IntPtr NativeMethodInfoPtr_CloseGroup_Public_Void_0;

		// Token: 0x040016E5 RID: 5861
		private static readonly IntPtr NativeMethodInfoPtr_Exists_Public_Boolean_XmlQualifiedName_0;

		// Token: 0x040016E6 RID: 5862
		private static readonly IntPtr NativeMethodInfoPtr_AddName_Public_Void_XmlQualifiedName_Object_0;

		// Token: 0x040016E7 RID: 5863
		private static readonly IntPtr NativeMethodInfoPtr_AddNamespaceList_Public_Void_NamespaceList_Object_0;

		// Token: 0x040016E8 RID: 5864
		private static readonly IntPtr NativeMethodInfoPtr_AddLeafNode_Private_Void_SyntaxTreeNode_0;

		// Token: 0x040016E9 RID: 5865
		private static readonly IntPtr NativeMethodInfoPtr_AddChoice_Public_Void_0;

		// Token: 0x040016EA RID: 5866
		private static readonly IntPtr NativeMethodInfoPtr_AddSequence_Public_Void_0;

		// Token: 0x040016EB RID: 5867
		private static readonly IntPtr NativeMethodInfoPtr_AddStar_Public_Void_0;

		// Token: 0x040016EC RID: 5868
		private static readonly IntPtr NativeMethodInfoPtr_AddPlus_Public_Void_0;

		// Token: 0x040016ED RID: 5869
		private static readonly IntPtr NativeMethodInfoPtr_AddQMark_Public_Void_0;

		// Token: 0x040016EE RID: 5870
		private static readonly IntPtr NativeMethodInfoPtr_AddLeafRange_Public_Void_Decimal_Decimal_0;

		// Token: 0x040016EF RID: 5871
		private static readonly IntPtr NativeMethodInfoPtr_Closure_Private_Void_InteriorNode_0;

		// Token: 0x040016F0 RID: 5872
		private static readonly IntPtr NativeMethodInfoPtr_Finish_Public_ContentValidator_Boolean_0;

		// Token: 0x040016F1 RID: 5873
		private static readonly IntPtr NativeMethodInfoPtr_CalculateTotalFollowposForRangeNodes_Private_Il2CppReferenceArray_1_BitSet_BitSet_Il2CppReferenceArray_1_BitSet_byref_BitSet_0;

		// Token: 0x040016F2 RID: 5874
		private static readonly IntPtr NativeMethodInfoPtr_CheckCMUPAWithLeafRangeNodes_Private_Void_BitSet_0;

		// Token: 0x040016F3 RID: 5875
		private static readonly IntPtr NativeMethodInfoPtr_GetApplicableMinMaxFollowPos_Private_BitSet_BitSet_BitSet_Il2CppReferenceArray_1_BitSet_0;

		// Token: 0x040016F4 RID: 5876
		private static readonly IntPtr NativeMethodInfoPtr_CheckUniqueParticleAttribution_Private_Void_BitSet_Il2CppReferenceArray_1_BitSet_0;

		// Token: 0x040016F5 RID: 5877
		private static readonly IntPtr NativeMethodInfoPtr_CheckUniqueParticleAttribution_Private_Void_BitSet_0;

		// Token: 0x040016F6 RID: 5878
		private static readonly IntPtr NativeMethodInfoPtr_BuildTransitionTable_Private_Il2CppReferenceArray_1_Il2CppStructArray_1_Int32_BitSet_Il2CppReferenceArray_1_BitSet_Int32_0;
	}
}
